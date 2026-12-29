#include "Skin.h"
#include <cstdlib>
#include <cstring>

using namespace Gdiplus;

static bool Same(const std::string& a, const char* b) { return _stricmp(a.c_str(), b) == 0; }

static std::string Upper(std::string text)
{
    for (char& c : text) c = (char)toupper((unsigned char)c);
    return text;
}

static std::wstring Wide(const std::string& text)
{
    int length = MultiByteToWideChar(CP_UTF8, 0, text.data(), (int)text.size(), nullptr, 0);
    std::wstring result(length, 0);
    MultiByteToWideChar(CP_UTF8, 0, text.data(), (int)text.size(), &result[0], length);
    return result;
}

std::string Node::Get(const char* name, const char* missing) const
{
    for (auto& attribute : attributes)
        if (Same(attribute.first, name)) return attribute.second;
    return missing;
}

const Node* Node::Child(const char* childTag, const char* name) const
{
    for (auto& child : children)
        if (Same(child.tag, childTag) && (!name || Same(child.Get("Name"), name))) return &child;
    return nullptr;
}

// Skins aren't always valid XML: comments hold runs of dashes and attributes repeat. A strict
// parser refused 20 of the 21 skins that this was tried with.
static Node Parse(std::string text)
{
    for (size_t start; (start = text.find("<!--")) != std::string::npos;)
    {
        size_t end = text.find("-->", start + 4);
        text.erase(start, end == std::string::npos ? std::string::npos : end + 3 - start);
    }

    Node root;
    std::vector<Node> open(1);
    auto close = [&] {
        Node done = std::move(open.back());
        open.pop_back();
        open.back().children.push_back(std::move(done));
    };
    size_t at = 0;
    const char* space = " \t\r\n";
    while ((at = text.find('<', at)) != std::string::npos)
    {
        size_t i = ++at;
        if (i < text.size() && text[i] == '/')
        {
            size_t end = text.find('>', i);
            if (end == std::string::npos) break;
            std::string tag = text.substr(i + 1, end - i - 1);
            tag.erase(tag.find_last_not_of(space) + 1);
            size_t depth = open.size();
            while (depth > 1 && !Same(open[depth - 1].tag, tag.c_str())) depth--;
            if (depth > 1)
                while (open.size() >= depth) close();
            at = end;
            continue;
        }
        if (i >= text.size() || !isalpha((unsigned char)text[i])) continue;

        Node node;
        size_t end = text.find_first_of(" \t\r\n/>", i);
        if (end == std::string::npos) break;
        node.tag = text.substr(i, end - i);
        i = end;
        bool closed = false;
        while (i < text.size() && text[i] != '>')
        {
            if (text[i] == '/') { closed = true; i++; continue; }
            if (strchr(space, text[i])) { i++; continue; }
            size_t nameEnd = text.find_first_of("= \t\r\n/>", i);
            if (nameEnd == std::string::npos) { i = text.size(); break; }
            if (nameEnd == i) { i++; continue; }
            std::string name = text.substr(i, nameEnd - i);
            i = text.find_first_not_of(space, nameEnd);
            if (i == std::string::npos) { i = text.size(); break; }
            if (text[i] != '=') continue;
            i = text.find_first_not_of(space, i + 1);
            if (i == std::string::npos) { i = text.size(); break; }
            if (text[i] != '"' && text[i] != '\'') continue;
            size_t valueEnd = text.find(text[i], i + 1);
            if (valueEnd == std::string::npos) { i = text.size(); break; }
            node.attributes.push_back({ name, text.substr(i + 1, valueEnd - i - 1) });
            i = valueEnd + 1;
            closed = false;
        }
        at = i;
        open.push_back(std::move(node));
        if (closed) close();
    }
    while (open.size() > 1) close();
    return std::move(open[0]);
}

std::unique_ptr<Skin> Skin::Load(const std::wstring& folder, const std::wstring& name)
{
    HANDLE file = CreateFileW((folder + L"\\main.xml").c_str(), GENERIC_READ, FILE_SHARE_READ, nullptr, OPEN_EXISTING, 0, nullptr);
    if (file == INVALID_HANDLE_VALUE) return nullptr;
    std::string text(min<DWORD>(GetFileSize(file, nullptr), 4 << 20), 0);
    DWORD read = 0;
    ReadFile(file, &text[0], (DWORD)text.size(), &read, nullptr);
    CloseHandle(file);
    text.resize(read);

    std::unique_ptr<Skin> skin(new Skin);
    skin->name = name;
    skin->folder = folder;
    Node document = Parse(text);
    if (const Node* top = document.Child("MJMS")) skin->root = *top;
    return skin->root.children.empty() ? nullptr : std::move(skin);
}

const Node* Skin::Find(const char* path) const
{
    std::string rest = path;
    const Node* node = &root;
    for (bool section = true; node && !rest.empty(); section = false)
    {
        size_t slash = rest.find('/');
        std::string step = rest.substr(0, slash);
        rest = slash == std::string::npos ? "" : rest.substr(slash + 1);
        const Node* next = section ? node->Child(step.c_str()) : node->Child("Entry", step.c_str());
        if (!next && !section)
        {
            // Several sizes of the same part
            const Node* group = node->Child("EntryGroup", step.c_str());
            if (group)
                for (auto& entry : group->children)
                    if (Same(entry.tag, "Entry") && (!next || atof(entry.Get("Scale", "1").c_str()) > atof(next->Get("Scale", "1").c_str())))
                        next = &entry;
        }
        node = next;
    }
    return node;
}

long Skin::Color(const char* path, const char* attribute) const
{
    const Node* node = Find(path);
    if (!node) return -1;
    std::string value = node->Get(attribute);
    if (value.empty())
        if (const Node* colors = node->Child("Colors")) value = colors->Get(attribute);
    if (value.size() != 6) return -1;
    char* end;
    long rgb = strtol(value.c_str(), &end, 16);
    return *end ? -1 : RGB(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255);
}

static std::vector<int> Bands(const std::string& text)
{
    std::vector<int> bands;
    for (size_t start = 0; start <= text.size();)
    {
        size_t comma = min(text.find(',', start), text.size());
        std::string band = text.substr(start, comma - start);
        bands.push_back(Upper(band).find("FLEX") != std::string::npos ? -1 : max(0, atoi(band.c_str())));
        start = comma + 1;
    }
    return bands;
}

const Skin::Picture* Skin::Part(const char* path) const
{
    auto known = pictures.find(path);
    if (known != pictures.end()) return known->second.get();
    std::unique_ptr<Picture>& saved = pictures[path];

    const Node* node = Find(path);
    std::string file = node ? node->Get("Bitmap") : "";
    // A skin can't point outside its own folder
    if (file.empty() || file.find_first_of("\\/:") != std::string::npos) return nullptr;

    std::unique_ptr<Picture> part(new Picture);
    {
        // Copied, because GDI+ keeps a file locked for as long as its bitmap is open
        Bitmap source((folder + L"\\" + Wide(file)).c_str());
        if (source.GetLastStatus() != Ok || !source.GetWidth() || !source.GetHeight()) return nullptr;
        int width = source.GetWidth(), height = source.GetHeight();
        part->bitmap.reset(new Bitmap(width, height, PixelFormat32bppPARGB));
        Graphics copy(part->bitmap.get());
        copy.DrawImage(&source, Rect(0, 0, width, height), 0, 0, width, height, UnitPixel);
    }
    part->images = max(1, atoi(node->Get("NumberImages", "1").c_str()));
    part->scale = atof(node->Get("Scale", "1").c_str());
    if (part->scale <= 0) part->scale = 1;

    std::string margins = node->Get("Margins");
    part->columns = { -1 };
    part->rows = { -1 };
    if (!margins.empty())
    {
        std::vector<int> sides = Bands(margins);
        sides.resize(4);
        part->columns = { sides[0], -1, sides[2] };
        part->rows = { sides[1], -1, sides[3] };
    }
    std::string columns = node->Get("Columns"), rows = node->Get("Rows", node->Get("Row").c_str());
    if (!columns.empty()) part->columns = Bands(columns);
    if (!rows.empty()) part->rows = Bands(rows);
    part->modes = "," + Upper(node->Get("Cells")) + "," + Upper(node->Get("DrawMode")) + ",";

    saved = std::move(part);
    return saved.get();
}

SIZE Skin::Size(const char* path, double scale) const
{
    const Picture* part = Part(path);
    if (!part) return { 0, 0 };
    double by = scale / part->scale;
    return { lround(part->bitmap->GetWidth() / part->images * by), lround(part->bitmap->GetHeight() * by) };
}

// Where each band starts and ends, both in the picture and where it is drawn
struct Span { int from, fromSize, to, toSize; };

static std::vector<Span> Arrange(const std::vector<int>& bands, int from, int to, double scale)
{
    int fixedFrom = 0, flexible = 0;
    for (int band : bands) band < 0 ? flexible++ : fixedFrom += band;
    double shrink = fixedFrom > 0 ? min(1.0, to / (fixedFrom * scale)) : 1;
    int fixedTo = 0;
    for (int band : bands)
        if (band >= 0) fixedTo += (int)lround(band * scale * shrink);
    int leftFrom = max(0, from - fixedFrom), leftTo = max(0, to - fixedTo);

    std::vector<Span> spans;
    int atFrom = 0, atTo = 0;
    for (int band : bands)
    {
        Span span = { atFrom, band, atTo, 0 };
        if (band < 0)
        {
            span.fromSize = leftFrom / flexible;
            span.toSize = leftTo / flexible;
            leftFrom -= span.fromSize;
            leftTo -= span.toSize;
            flexible--;
        }
        else
            span.toSize = (int)lround(band * scale * shrink);
        atFrom += span.fromSize;
        atTo += span.toSize;
        spans.push_back(span);
    }
    return spans;
}

bool Skin::Draw(Graphics& target, const char* path, int image, RECT to, double scale) const
{
    const Picture* part = Part(path);
    if (!part) return false;
    int width = part->bitmap->GetWidth() / part->images, height = part->bitmap->GetHeight();
    if (image >= part->images) image = image % 2 && part->images % 2 == 0 ? 1 : 0;
    double by = scale / part->scale;

    target.SetInterpolationMode(InterpolationModeHighQualityBicubic);
    target.SetPixelOffsetMode(PixelOffsetModeHalf);
    ImageAttributes edges;
    edges.SetWrapMode(WrapModeTileFlipXY); // Without this, the edges of each piece fade out

    auto columns = Arrange(part->columns, width, to.right - to.left, by);
    auto rows = Arrange(part->rows, height, to.bottom - to.top, by);
    for (size_t r = 0; r < rows.size(); r++)
        for (size_t c = 0; c < columns.size(); c++)
        {
            Span x = columns[c], y = rows[r];
            if (x.fromSize <= 0 || y.fromSize <= 0 || x.toSize <= 0 || y.toSize <= 0) continue;

            std::string cell = std::string(",") + (char)('A' + c) + std::to_string(r + 1) + "-";
            if (part->modes.find(cell + "SKIP,") != std::string::npos) continue;
            bool across = part->modes.find(cell + "TILE,") != std::string::npos || part->modes.find(cell + "HTILE,") != std::string::npos;
            bool down = part->modes.find(cell + "TILE,") != std::string::npos || part->modes.find(cell + "VTILE,") != std::string::npos;
            if (columns.size() == 3 && rows.size() == 3)
            {
                // The older way of saying it, with the nine pieces called A to I
                std::string region = std::string(",REGION_") + (char)('A' + r * 3 + c) + "_";
                across |= part->modes.find(region + "TILE,") != std::string::npos || part->modes.find(region + "HTILE,") != std::string::npos;
                down |= part->modes.find(region + "TILE,") != std::string::npos || part->modes.find(region + "VTILE,") != std::string::npos;
            }

            Rect box(to.left + x.to, to.top + y.to, x.toSize, y.toSize);
            int stepX = across ? max(1, (int)lround(x.fromSize * by)) : box.Width;
            int stepY = down ? max(1, (int)lround(y.fromSize * by)) : box.Height;
            GraphicsState state = target.Save();
            target.SetClip(box, CombineModeIntersect);
            for (int py = box.Y; py < box.GetBottom(); py += stepY)
                for (int px = box.X; px < box.GetRight(); px += stepX)
                    target.DrawImage(part->bitmap.get(), Rect(px, py, stepX, stepY),
                        image * width + x.from, y.from, x.fromSize, y.fromSize, UnitPixel, &edges);
            target.Restore(state);
        }
    return true;
}
