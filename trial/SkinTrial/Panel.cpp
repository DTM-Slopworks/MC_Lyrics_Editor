// The same controls four times. Media Center gets three chances to paint real Windows controls,
// and the fourth column is drawn by the plugin from the skin's own files.
#include "Panel.h"
#include "MediaCenter.h"
#include "Skin.h"
#include <windowsx.h>
#include <commctrl.h>
#include <shlobj.h>
#include <cstdarg>
#include <cstdio>
#include <cwctype>

using namespace Gdiplus;

static const wchar_t PanelClass[] = L"LyricsEditorSkinTrial";
static const wchar_t GroupClass[] = L"LyricsEditorSkinTrialGroup";
static const wchar_t* const Titles[] = {
    L"1. Left alone", L"2. Skinned one by one", L"3. Skinning turned on first", L"4. From the skin's files"
};
static const wchar_t* const Tracks[] = { L"First song", L"Second song", L"Third song", L"Fourth song", L"Fifth song", L"Sixth song", L"Seventh song", L"Eighth song", L"Ninth song", L"Tenth song" };

enum { ButtonY = 0, EditY = 38, ComboY = 74, CheckY = 112, ListY = 146, ListHeight = 142, ProgressY = 300, SliderY = 326, GroupHeight = 362 };

class Panel
{
    struct Control { const wchar_t* name; HWND window; LONG_PTR procedure; };
    struct Column { HWND group = nullptr; std::vector<Control> controls; };

    HWND window = nullptr;
    HINSTANCE module;
    MediaCenter mediaCenter;
    ULONG_PTR gdiplus = 0;
    HFONT font = nullptr, bold = nullptr;
    double scale = 1;
    Column native[3];
    std::unique_ptr<Skin> skin;
    std::vector<long> colors;
    std::wstring report, folder, found, setting;
    std::wstring history; // Kept when the skin is switched, to show which source noticed and when
    DWORD opened = GetTickCount();
    int step = 0;
    int hot = 0, held = 0; // The drawn control under the mouse, and the one being pressed
    bool checked = true, tracking = false;

    int Px(int size) const { return (int)lround(size * scale); }

    void Write(const wchar_t* format, ...)
    {
        wchar_t line[1024];
        va_list arguments;
        va_start(arguments, format);
        _vsnwprintf(line, 1023, format, arguments);
        va_end(arguments);
        line[1023] = 0;
        report += line;
        report += L"\r\n";
    }

    void SaveReport()
    {
        int length = WideCharToMultiByte(CP_UTF8, 0, report.data(), (int)report.size(), nullptr, 0, nullptr, nullptr);
        std::string text(length, 0);
        WideCharToMultiByte(CP_UTF8, 0, report.data(), (int)report.size(), &text[0], length, nullptr, nullptr);
        HANDLE file = CreateFileW((folder + L"\\report.txt").c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS, 0, nullptr);
        if (file == INVALID_HANDLE_VALUE) return;
        DWORD written;
        WriteFile(file, text.data(), length, &written, nullptr);
        CloseHandle(file);
    }

    // --- Finding the skin ---

    static std::vector<long> ReadColors(MediaCenter& from)
    {
        std::vector<long> result;
        for (const wchar_t* item : { L"List", L"Tree" })
            for (const wchar_t* attribute : { L"BackColor", L"TextColor", L"SelectedBackColor", L"SelectedTextColor" })
                result.push_back(from.GetSkinInfo(item, attribute));
        return result;
    }

    // Where J. River's developer said the name is, for Media Center 14:
    // https://yabb.jriver.com/interact/index.php/topic,53656.0.html
    static std::wstring ReadSetting()
    {
        wchar_t program[MAX_PATH] = L"";
        GetModuleFileNameW(nullptr, program, MAX_PATH);
        std::wstring path = program;
        size_t start = path.rfind(L"Media Center ");
        if (start == std::wstring::npos) return L"";
        size_t end = start + 13;
        while (end < path.size() && iswdigit(path[end])) end++;
        std::wstring product = path.substr(start, end - start);
        for (const wchar_t* company : { L"J. River", L"JRiver" })
        {
            wchar_t value[1024] = L"";
            DWORD size = sizeof value;
            std::wstring key = std::wstring(L"Software\\") + company + L"\\" + product + L"\\Properties";
            if (!RegGetValueW(HKEY_CURRENT_USER, key.c_str(), L"Standard View Skin", RRF_RT_REG_SZ, nullptr, value, &size) && value[0]) return value;
        }
        return L"";
    }

    // The setting could be a name, a folder or a file in the folder
    static bool Names(const std::wstring& value, const std::wstring& skinName)
    {
        for (size_t start = 0; start <= value.size();)
        {
            size_t end = min(value.find_first_of(L"\\/", start), value.size());
            if (_wcsicmp(value.substr(start, end - start).c_str(), skinName.c_str()) == 0) return true;
            start = end + 1;
        }
        return false;
    }

    // In case it is somewhere else now
    void SearchRegistry(HKEY key, const std::wstring& path, const std::vector<std::wstring>& names, int depth, std::vector<std::wstring>& hits)
    {
        wchar_t name[256];
        for (DWORD i = 0; i < 2000; i++)
        {
            wchar_t text[512];
            DWORD nameLength = 256, size = sizeof text - 2, type;
            LONG result = RegEnumValueW(key, i, name, &nameLength, nullptr, &type, (BYTE*)text, &size);
            if (result == ERROR_MORE_DATA) continue;
            if (result) break;
            if (type != REG_SZ) continue;
            text[size / 2] = 0;
            std::wstring value = text;
            for (auto& skinName : names)
                if (_wcsicmp(value.c_str(), skinName.c_str()) == 0 ||
                    (value.size() > skinName.size() && _wcsicmp(value.c_str() + value.size() - skinName.size() - 1, (L"\\" + skinName).c_str()) == 0))
                {
                    Write(L"  Registry: %ls\\%ls names %ls", path.c_str(), name, skinName.c_str());
                    hits.push_back(skinName);
                }
        }
        if (depth == 0) return;
        for (DWORD i = 0; i < 2000; i++)
        {
            DWORD nameLength = 256;
            if (RegEnumKeyExW(key, i, name, &nameLength, nullptr, nullptr, nullptr, nullptr)) break;
            HKEY child;
            if (RegOpenKeyExW(key, name, 0, KEY_READ, &child)) continue;
            SearchRegistry(child, path + L"\\" + name, names, depth - 1, hits);
            RegCloseKey(child);
        }
    }

    void FindSkin()
    {
        colors = ReadColors(mediaCenter);
        setting = ReadSetting();
        skin.reset();
        wchar_t path[MAX_PATH] = L"";
        GetModuleFileNameW(nullptr, path, MAX_PATH);
        std::wstring program = path;
        std::wstring skins = program.substr(0, program.find_last_of(L'\\')) + L"\\Skins\\Standard View";
        Write(L"Looking for skins in %ls", skins.c_str());
        Write(L"  Media Center's colors: %06lx %06lx %06lx %06lx, %06lx %06lx %06lx %06lx (blue, green, red)", colors[0], colors[1], colors[2], colors[3], colors[4], colors[5], colors[6], colors[7]);

        struct Candidate { std::unique_ptr<Skin> skin; int score; };
        std::vector<Candidate> candidates;
        std::vector<std::wstring> names;
        WIN32_FIND_DATAW entry;
        HANDLE search = FindFirstFileW((skins + L"\\*").c_str(), &entry);
        if (search != INVALID_HANDLE_VALUE)
        {
            do
            {
                if (!(entry.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) || entry.cFileName[0] == L'.') continue;
                std::unique_ptr<Skin> candidate = Skin::Load(skins + L"\\" + entry.cFileName, entry.cFileName);
                if (!candidate) { Write(L"  Could not read %ls", entry.cFileName); continue; }
                names.push_back(entry.cFileName);
                int score = 0, i = 0;
                for (const char* section : { "LIST", "TREE" })
                    for (const char* attribute : { "Back", "Text", "SelectedBack", "SelectedText" })
                    {
                        long color = candidate->Color(section, attribute);
                        if (color != -1) score += color == colors[i] ? 1 : -1;
                        i++;
                    }
                candidates.push_back({ std::move(candidate), score });
            } while (FindNextFileW(search, &entry));
            FindClose(search);
        }

        std::vector<std::wstring> hits;
        HKEY key;
        if (!RegOpenKeyExW(HKEY_CURRENT_USER, L"Software\\J. River", 0, KEY_READ, &key))
        {
            SearchRegistry(key, L"HKCU\\Software\\J. River", names, 5, hits);
            RegCloseKey(key);
        }

        std::stable_sort(candidates.begin(), candidates.end(), [](const Candidate& a, const Candidate& b) { return a.score > b.score; });
        for (size_t i = 0; i < candidates.size() && i < 3; i++)
            Write(L"  %ls: color match score %d (8 is best)", candidates[i].skin->name.c_str(), candidates[i].score);
        Write(L"The setting \"Standard View Skin\" says: %ls", setting.empty() ? L"(not there)" : setting.c_str());
        std::wstring byColor;
        for (auto& candidate : candidates)
            if (candidate.score >= 3 && candidate.score == candidates[0].score) byColor += (byColor.empty() ? L"" : L" or ") + candidate.skin->name;
        if (byColor.empty()) byColor = L"no match";
        for (auto& candidate : candidates)
            if (Names(setting, candidate.skin->name))
            {
                skin = std::move(candidate.skin);
                found = skin->name + L"  (setting: " + setting + L"; colors: " + byColor + L")";
                Write(L"The skin is %ls, from the setting. By color: %ls", skin->name.c_str(), byColor.c_str());
                return;
            }

        if (candidates.empty() || candidates[0].score < 3)
        {
            found = L"couldn't tell which skin is on";
            Write(L"No skin matches those colors.");
            return;
        }
        // Two skins can share all their colors, and then the registry may know
        size_t pick = 0;
        for (size_t i = 0; i < candidates.size() && candidates[i].score == candidates[0].score; i++)
            if (std::find(hits.begin(), hits.end(), candidates[i].skin->name) != hits.end()) { pick = i; break; }
        skin = std::move(candidates[pick].skin);
        found = skin->name + L"  (setting: " + (setting.empty() ? L"not found" : setting) + L"; colors: " + byColor + L")";
        Write(L"The skin is %ls, from its colors", skin->name.c_str());
    }

    // --- Real Windows controls ---

    void Create(int index)
    {
        Column& column = native[index];
        if (column.group) DestroyWindow(column.group);
        column = Column();
        column.group = CreateWindowExW(WS_EX_CONTROLPARENT, GroupClass, L"", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, 10, 10, window, nullptr, module, nullptr);

        auto add = [&](const wchar_t* name, const wchar_t* type, const wchar_t* text, DWORD style, DWORD extended = 0) {
            HWND control = CreateWindowExW(extended, type, text, WS_CHILD | WS_VISIBLE | style, 0, 0, 10, 10, column.group, nullptr, module, nullptr);
            SendMessageW(control, WM_SETFONT, (WPARAM)font, TRUE);
            column.controls.push_back({ name, control, control ? GetWindowLongPtrW(control, GWLP_WNDPROC) : 0 });
            return control;
        };
        add(L"button", L"BUTTON", L"Save", BS_PUSHBUTTON | WS_TABSTOP);
        add(L"disabled button", L"BUTTON", L"Disabled", BS_PUSHBUTTON | WS_DISABLED);
        add(L"text box", L"EDIT", L"Text box", ES_AUTOHSCROLL | WS_TABSTOP, WS_EX_CLIENTEDGE);
        HWND combo = add(L"drop-down", L"COMBOBOX", L"", CBS_DROPDOWNLIST | WS_VSCROLL | WS_TABSTOP);
        for (const wchar_t* text : { L"Drop-down", L"Another" }) SendMessageW(combo, CB_ADDSTRING, 0, (LPARAM)text);
        SendMessageW(combo, CB_SETCURSEL, 0, 0);
        HWND check = add(L"checkbox", L"BUTTON", L"Checkbox", BS_AUTOCHECKBOX | WS_TABSTOP);
        SendMessageW(check, BM_SETCHECK, BST_CHECKED, 0);
        HWND radio = add(L"radio button", L"BUTTON", L"Option", BS_AUTORADIOBUTTON | WS_TABSTOP);
        SendMessageW(radio, BM_SETCHECK, BST_CHECKED, 0);

        HWND list = add(L"list", WC_LISTVIEWW, L"", LVS_REPORT | LVS_SHOWSELALWAYS | LVS_SINGLESEL | WS_TABSTOP, WS_EX_CLIENTEDGE);
        ListView_SetExtendedListViewStyle(list, LVS_EX_FULLROWSELECT);
        LVCOLUMNW header = {};
        header.mask = LVCF_TEXT | LVCF_WIDTH;
        header.cx = Px(130);
        header.pszText = const_cast<wchar_t*>(L"Name");
        SendMessageW(list, LVM_INSERTCOLUMNW, 0, (LPARAM)&header);
        for (int i = 0; i < 10; i++)
        {
            LVITEMW item = {};
            item.mask = LVIF_TEXT;
            item.iItem = i;
            item.pszText = const_cast<wchar_t*>(Tracks[i]);
            SendMessageW(list, LVM_INSERTITEMW, 0, (LPARAM)&item);
        }
        ListView_SetItemState(list, 1, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);

        HWND progress = add(L"progress bar", PROGRESS_CLASSW, L"", 0);
        SendMessageW(progress, PBM_SETPOS, 60, 0);
        HWND slider = add(L"slider", TRACKBAR_CLASSW, L"", TBS_HORZ | TBS_NOTICKS | WS_TABSTOP);
        SendMessageW(slider, TBM_SETPOS, TRUE, 40);
    }

    void Skin1by1(int index)
    {
        for (Control& control : native[index].controls)
        {
            HRESULT code = mediaCenter.SkinWindow(control.window, true);
            if (FAILED(code)) Write(L"  SkinWindow failed for the %ls: 0x%08lx", control.name, code);
        }
        HRESULT code = mediaCenter.SkinWindow(native[index].group, true);
        Write(L"  SkinWindow for the group: 0x%08lx", code);
    }

    static std::wstring Owner(LONG_PTR procedure)
    {
        HMODULE owner;
        wchar_t path[MAX_PATH] = L"?";
        if (GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT, (LPCWSTR)procedure, &owner))
            GetModuleFileNameW(owner, path, MAX_PATH);
        std::wstring name = path;
        return name.substr(name.find_last_of(L'\\') + 1);
    }

    // Whoever paints a control has to handle its messages, so this shows if Media Center took it over
    void Describe(int index)
    {
        for (Control& control : native[index].controls)
        {
            LONG_PTR now = GetWindowLongPtrW(control.window, GWLP_WNDPROC);
            Write(L"  %ls: handled by %ls%ls", control.name, Owner(now).c_str(),
                now == control.procedure ? L"" : (L", was " + Owner(control.procedure)).c_str());
        }
        LONG_PTR group = GetWindowLongPtrW(native[index].group, GWLP_WNDPROC);
        Write(L"  the group: handled by %ls", Owner(group).c_str());
    }

    // --- Pictures of what is on screen ---

    static CLSID PngEncoder()
    {
        // GDI+'s own PNG encoder always has this id
        return { 0x557cf406, 0x1a04, 0x11d3, { 0x9a, 0x73, 0x00, 0x00, 0xf8, 0x1e, 0xf3, 0x2e } };
    }

    void SavePicture(const wchar_t* name)
    {
        RECT area;
        GetClientRect(window, &area);
        if (area.right < 1 || area.bottom < 1) return;
        HDC screen = GetDC(window), memory = CreateCompatibleDC(screen);
        HBITMAP bitmap = CreateCompatibleBitmap(screen, area.right, area.bottom);
        HGDIOBJ old = SelectObject(memory, bitmap);
        PrintWindow(window, memory, PW_CLIENTONLY | 2 /* PW_RENDERFULLCONTENT */);
        SelectObject(memory, old);
        CLSID png = PngEncoder();
        Bitmap(bitmap, nullptr).Save((folder + L"\\" + name).c_str(), &png, nullptr);
        DeleteObject(bitmap);
        DeleteDC(memory);
        ReleaseDC(window, screen);
    }

    // --- The order things happen in ---

    static BOOL CALLBACK FindVersion3(HWND child, LPARAM result)
    {
        wchar_t type[64] = L"";
        GetClassNameW(child, type, 64);
        if (wcsncmp(type, L"WindowsForms10.", 15) == 0) *(bool*)result = true;
        return !*(bool*)result;
    }

    void Start()
    {
        report.clear();
        SYSTEMTIME now;
        GetLocalTime(&now);
        Write(L"Lyrics Editor skin trial, %04d-%02d-%02d %02d:%02d", now.wYear, now.wMonth, now.wDay, now.wHour, now.wMinute);
        Write(L"Media Center %ls, %d-bit, display scaling %d%%", mediaCenter.Version().c_str(), (int)sizeof(void*) * 8, (int)lround(scale * 100));
        FindSkin();

        Write(L"Columns 1 and 2: made without touching Media Center's skinning switch");
        Create(0);
        Create(1);
        Describe(0);
        Write(L"Column 2, after SkinWindow:");
        Skin1by1(1);
        Describe(1);
        if (native[2].group) DestroyWindow(native[2].group);
        native[2] = Column();
        Layout();
        InvalidateRect(window, nullptr, TRUE);
        step = 1;
        SetTimer(window, 1, 700, nullptr);
    }

    void Next()
    {
        if (!IsWindowVisible(window)) return;
        if (step == 1)
        {
            // Taken first, because the switch could change the first two columns as well
            SavePicture(L"before-switch.png");
            Write(L"Column 3: EnableSkinning(1) gave 0x%08lx", mediaCenter.EnableSkinning(true));
            Create(2);
            Describe(2);
            Write(L"Column 3, after SkinWindow:");
            Skin1by1(2);
            Describe(2);

            // Lyrics Editor 3 runs with skinning off, so put that back if it's open
            bool version3 = false;
            EnumChildWindows(GetAncestor(window, GA_ROOT), FindVersion3, (LPARAM)&version3);
            if (version3) Write(L"Lyrics Editor 3 is open. EnableSkinning(0) gave 0x%08lx", mediaCenter.EnableSkinning(false));
            Layout();
            step = 2;
        }
        else if (step == 2)
        {
            SavePicture(L"after-switch.png");
            Write(L"Column 1 at the end:");
            Describe(0);
            if (!history.empty()) report += L"Skin switches:\r\n" + history;
            Write(L"Done.");
            SaveReport();
            step = 3;
            SetTimer(window, 1, 1000, nullptr);
        }
        else
        {
            // The skin was switched, if either of these changed
            bool newColors = ReadColors(mediaCenter) != colors;
            std::wstring now = ReadSetting();
            if (!newColors && now == setting) return;
            wchar_t line[1200];
            _snwprintf(line, 1199, L"  %lu s after opening: colors %ls, setting %ls (%ls)\r\n", (GetTickCount() - opened) / 1000,
                newColors ? L"changed" : L"same", now == setting ? L"same" : L"changed", now.c_str());
            line[1199] = 0;
            history += line;
            Start();
        }
    }

    // --- Layout ---

    RECT ColumnArea(int index) const
    {
        RECT area;
        GetClientRect(window, &area);
        int gap = Px(16), width = max(Px(150), (int)(area.right - gap * 5) / 4);
        int left = gap + index * (width + gap), top = Px(92);
        return { left, top, left + width, top + Px(GroupHeight) };
    }

    void Layout()
    {
        for (int i = 0; i < 3; i++)
        {
            if (!native[i].group) continue;
            RECT area = ColumnArea(i);
            int width = area.right - area.left, half = (width - Px(8)) / 2;
            MoveWindow(native[i].group, area.left, area.top, width, area.bottom - area.top, TRUE);
            struct { int x, y, w, h; } places[] = {
                { 0, Px(ButtonY), half, Px(28) }, { half + Px(8), Px(ButtonY), half, Px(28) },
                { 0, Px(EditY), width, Px(26) }, { 0, Px(ComboY), width, Px(200) },
                { 0, Px(CheckY), half, Px(24) }, { half + Px(8), Px(CheckY), half, Px(24) },
                { 0, Px(ListY), width, Px(ListHeight) }, { 0, Px(ProgressY), width, Px(16) }, { 0, Px(SliderY), width, Px(30) }
            };
            for (size_t c = 0; c < native[i].controls.size(); c++)
                MoveWindow(native[i].controls[c].window, places[c].x, places[c].y, places[c].w, places[c].h, TRUE);
        }
        InvalidateRect(window, nullptr, TRUE);
    }

    // --- The column drawn from the skin's files ---

    enum { SaveButton = 1, CheckBoxItem = 3, FirstRow = 10 };

    std::vector<std::pair<int, RECT>> Targets() const
    {
        RECT a = ColumnArea(3);
        int half = (a.right - a.left - Px(8)) / 2;
        return {
            { SaveButton, { a.left, a.top + Px(ButtonY), a.left + half, a.top + Px(ButtonY + 28) } },
            { CheckBoxItem, { a.left, a.top + Px(CheckY), a.left + half, a.top + Px(CheckY + 24) } },
        };
    }

    int At(int x, int y) const
    {
        POINT point = { x, y };
        for (auto& target : Targets())
            if (PtInRect(&target.second, point)) return target.first;
        return 0;
    }

    static COLORREF Or(long color, COLORREF otherwise) { return color == -1 ? otherwise : (COLORREF)color; }

    void Text(HDC dc, const wchar_t* text, RECT area, COLORREF color, UINT format = DT_LEFT) const
    {
        SetTextColor(dc, color);
        DrawTextW(dc, text, -1, &area, format | DT_VCENTER | DT_SINGLELINE | DT_END_ELLIPSIS | DT_NOPREFIX);
    }

    static void Fill(HDC dc, RECT area, COLORREF color)
    {
        HBRUSH brush = CreateSolidBrush(color);
        FillRect(dc, &area, brush);
        DeleteObject(brush);
    }

    // Pictures go through GDI+ and text through GDI, so each picture is finished before text is put on it
    bool Picture(HDC dc, const char* part, int image, RECT area) const
    {
        Graphics graphics(dc);
        return skin->Draw(graphics, part, image, area, scale);
    }

    void DrawFromFiles(HDC dc) const
    {
        RECT a = ColumnArea(3);
        int width = a.right - a.left, half = (width - Px(8)) / 2;
        COLORREF dialogText = Or(skin->Color("FRAME", "Text"), PageText());

        // Buttons
        State state = held == SaveButton && hot == SaveButton ? Pressed : hot == SaveButton ? Over : Normal;
        RECT button = { a.left, a.top + Px(ButtonY), a.left + half, a.top + Px(ButtonY + 28) };
        const char* const shades[] = { "Text", "OverText", "PressedText", "DisabledText" };
        for (int i = 0; i < 2; i++)
        {
            State now = i ? Disabled : state;
            Picture(dc, "FRAME/Button", now, button);
            COLORREF color = Or(skin->Color("FRAME/Button", shades[now]), Or(skin->Color("FRAME/Button", "Text"), Or(skin->Color("FRAME", i ? "DisabledText" : "Text"), dialogText)));
            Text(dc, i ? L"Disabled" : L"Save", button, color, DT_CENTER);
            OffsetRect(&button, half + Px(8), 0);
        }

        // Text box and drop-down
        RECT edit = { a.left, a.top + Px(EditY), a.right, a.top + Px(EditY + 26) };
        if (!Picture(dc, "FRAME/Edit/Background", Normal, edit)) Fill(dc, edit, Or(skin->Color("FRAME/Edit", "Back"), RGB(255, 255, 255)));
        InflateRect(&edit, -Px(7), 0);
        Text(dc, L"Text box", edit, Or(skin->Color("FRAME/Edit", "Text"), dialogText));

        RECT combo = { a.left, a.top + Px(ComboY), a.right, a.top + Px(ComboY + 26) };
        if (!Picture(dc, "FRAME/ComboBox/Background", Normal, combo) && !Picture(dc, "FRAME/Edit/Background", Normal, combo))
            Fill(dc, combo, Or(skin->Color("FRAME/ComboBox", "Back"), Or(skin->Color("FRAME/Edit", "Back"), RGB(255, 255, 255))));
        RECT arrow = combo;
        arrow.left = arrow.right - Px(20);
        Picture(dc, "FRAME/ComboBox", Normal, arrow);
        InflateRect(&combo, -Px(7), 0);
        combo.right = arrow.left;
        Text(dc, L"Drop-down", combo, Or(skin->Color("FRAME/ComboBox", "Text"), dialogText));

        // Checkbox and radio button. These strips alternate between off and on.
        for (int i = 0; i < 2; i++)
        {
            const char* part = i ? "FRAME/RadioButton" : "FRAME/CheckBox";
            SIZE size = skin->Size(part, scale);
            int left = a.left + i * (half + Px(8)), top = a.top + Px(CheckY) + (Px(24) - size.cy) / 2;
            State now = i ? Normal : held == CheckBoxItem && hot == CheckBoxItem ? Pressed : hot == CheckBoxItem ? Over : Normal;
            Picture(dc, part, now * 2 + (i || checked), { left, top, left + size.cx, top + size.cy });
            Text(dc, i ? L"Option" : L"Checkbox", { left + size.cx + Px(5), a.top + Px(CheckY), left + half, a.top + Px(CheckY + 24) }, dialogText);
        }

        // List, with its heading, selected row and scroll bar
        RECT list = { a.left, a.top + Px(ListY), a.right, a.top + Px(ListY + ListHeight) };
        COLORREF listText = Or(skin->Color("LIST", "Text"), dialogText);
        Fill(dc, list, Or(skin->Color("LIST", "Back"), RGB(255, 255, 255)));
        int bar = Px(16), row = Px(20);
        RECT heading = { list.left, list.top, list.right - bar, list.top + Px(22) };
        Picture(dc, "LIST/HeaderBar", Normal, heading);
        InflateRect(&heading, -Px(6), 0);
        Text(dc, L"Name", heading, Or(skin->Color("LIST/HeaderBar", "TextColor"), listText));
        for (int i = 0; i < 6; i++)
        {
            RECT line = { list.left, list.top + Px(22) + i * row, list.right - bar, list.top + Px(22) + (i + 1) * row };
            line.bottom = min(line.bottom, list.bottom);
            if (i == 1 && !Picture(dc, "LIST/Selection", 0, line)) Fill(dc, line, Or(skin->Color("LIST", "SelectedBack"), GetSysColor(COLOR_HIGHLIGHT)));
            InflateRect(&line, -Px(6), 0);
            Text(dc, Tracks[i], line, i == 1 ? Or(skin->Color("LIST", "SelectedText"), listText) : listText);
        }
        RECT track = { list.right - bar, list.top, list.right, list.bottom };
        Picture(dc, "SCROLLBAR/VerticalBackground", Normal, track);
        Picture(dc, "SCROLLBAR/VerticalUpArrow", Normal, { track.left, track.top, track.right, track.top + bar });
        Picture(dc, "SCROLLBAR/VerticalUpArrowGlyph", Normal, { track.left, track.top, track.right, track.top + bar });
        Picture(dc, "SCROLLBAR/VerticalDownArrow", Normal, { track.left, track.bottom - bar, track.right, track.bottom });
        Picture(dc, "SCROLLBAR/VerticalDownArrowGlyph", Normal, { track.left, track.bottom - bar, track.right, track.bottom });
        Picture(dc, "SCROLLBAR/VerticalHandle", Normal, { track.left, track.top + bar, track.right, track.top + bar + Px(55) });

        // Progress bar and slider
        RECT progress = { a.left, a.top + Px(ProgressY), a.right, a.top + Px(ProgressY + 16) };
        Picture(dc, "PROGRESSBAR/Back", 0, progress);
        progress.right = progress.left + width * 6 / 10;
        Picture(dc, "PROGRESSBAR/Front", 0, progress);

        int middle = a.top + Px(SliderY + 15);
        SIZE groove = skin->Size("SLIDER/HorizontalBackground", scale), handle = skin->Size("SLIDER/HorizontalHandle", scale);
        Picture(dc, "SLIDER/HorizontalBackground", 0, { a.left, middle - groove.cy / 2, a.right, middle - groove.cy / 2 + groove.cy });
        int left = a.left + (width - handle.cx) * 4 / 10;
        Picture(dc, "SLIDER/HorizontalHandle", Normal, { left, middle - handle.cy / 2, left + handle.cx, middle - handle.cy / 2 + handle.cy });
    }

    COLORREF Page() const
    {
        if (skin) return Or(skin->Color("FRAME/DialogBack", "BackColor"), Or(skin->Color("LIST", "Back"), GetSysColor(COLOR_BTNFACE)));
        return colors.size() && colors[0] != -1 ? (COLORREF)colors[0] : GetSysColor(COLOR_BTNFACE);
    }

    // Text for the page itself, readable whatever the skin says
    COLORREF PageText() const
    {
        COLORREF page = Page();
        return GetRValue(page) * 3 + GetGValue(page) * 6 + GetBValue(page) > 1280 ? RGB(20, 20, 20) : RGB(235, 235, 235);
    }

    void Paint()
    {
        PAINTSTRUCT paint;
        HDC screen = BeginPaint(window, &paint);
        PaintOn(screen);
        EndPaint(window, &paint);
    }

    void PaintOn(HDC screen)
    {
        RECT area;
        GetClientRect(window, &area);
        HDC dc = CreateCompatibleDC(screen);
        HBITMAP bitmap = CreateCompatibleBitmap(screen, max(1L, area.right), max(1L, area.bottom));
        HGDIOBJ oldBitmap = SelectObject(dc, bitmap);
        Fill(dc, area, Page());
        if (skin) Picture(dc, "FRAME/DialogBack", 0, area);
        SetBkMode(dc, TRANSPARENT);

        HGDIOBJ oldFont = SelectObject(dc, bold);
        int gap = Px(16);
        Text(dc, (L"Skin: " + found).c_str(), { gap, Px(10), area.right - gap, Px(32) }, PageText());
        SelectObject(dc, font);
        Text(dc, L"Media Center paints 1 to 3, if it can. The plugin draws 4 itself. Which looks like your skin?", { gap, Px(32), area.right - gap, Px(54) }, PageText());
        for (int i = 0; i < 4; i++)
        {
            RECT column = ColumnArea(i);
            Text(dc, Titles[i], { column.left, column.top - Px(28), column.right, column.top - Px(6) }, PageText());
        }
        if (skin) DrawFromFiles(dc);
        else Text(dc, L"No skin found", ColumnArea(3), PageText(), DT_CENTER);

        BitBlt(screen, 0, 0, area.right, area.bottom, dc, 0, 0, SRCCOPY);
        SelectObject(dc, oldFont);
        SelectObject(dc, oldBitmap);
        DeleteObject(bitmap);
        DeleteDC(dc);
    }

    void MouseMoved(int target)
    {
        if (!tracking)
        {
            TRACKMOUSEEVENT track = { sizeof track, TME_LEAVE, window, 0 };
            tracking = TrackMouseEvent(&track) != 0;
        }
        if (target != hot) { hot = target; Redraw(); }
    }

    void Redraw()
    {
        RECT column = ColumnArea(3);
        InvalidateRect(window, &column, FALSE);
    }

    LRESULT Handle(UINT message, WPARAM w, LPARAM l)
    {
        switch (message)
        {
        case WM_ERASEBKGND: return 1;
        case WM_PAINT: Paint(); return 0;
        case WM_PRINTCLIENT: PaintOn((HDC)w); return 0;
        case WM_SIZE: Layout(); return 0;
        case WM_TIMER: Next(); return 0;
        case WM_MOUSEMOVE: MouseMoved(At(GET_X_LPARAM(l), GET_Y_LPARAM(l))); return 0;
        case WM_MOUSELEAVE: tracking = false; hot = 0; Redraw(); return 0;
        case WM_LBUTTONDOWN: held = At(GET_X_LPARAM(l), GET_Y_LPARAM(l)); SetCapture(window); Redraw(); return 0;
        case WM_LBUTTONUP:
            if (held == CheckBoxItem && hot == CheckBoxItem) checked = !checked;
            held = 0;
            ReleaseCapture();
            Redraw();
            return 0;
        case WM_DESTROY: KillTimer(window, 1); return 0;
        }
        return DefWindowProcW(window, message, w, l);
    }

    static LRESULT CALLBACK Procedure(HWND window, UINT message, WPARAM w, LPARAM l)
    {
        Panel* panel = (Panel*)GetWindowLongPtrW(window, GWLP_USERDATA);
        if (message == WM_NCDESTROY && panel)
        {
            SetWindowLongPtrW(window, GWLP_USERDATA, 0);
            delete panel;
            return 0;
        }
        return panel ? panel->Handle(message, w, l) : DefWindowProcW(window, message, w, l);
    }

public:
    Panel(HINSTANCE module, IDispatch* object) : module(module), mediaCenter(object)
    {
        GdiplusStartupInput input;
        GdiplusStartup(&gdiplus, &input, nullptr);
        wchar_t path[MAX_PATH] = L"";
        SHGetFolderPathW(nullptr, CSIDL_LOCAL_APPDATA, nullptr, 0, path);
        folder = std::wstring(path) + L"\\Lyrics Editor Skin Trial";
        CreateDirectoryW(folder.c_str(), nullptr);
    }

    ~Panel()
    {
        skin.reset();
        if (font) DeleteObject(font);
        if (bold) DeleteObject(bold);
        GdiplusShutdown(gdiplus);
    }

    HWND Open(HWND parent)
    {
        WNDCLASSW type = {};
        type.lpfnWndProc = Procedure;
        type.hInstance = module;
        type.lpszClassName = PanelClass;
        type.hCursor = LoadCursor(nullptr, IDC_ARROW);
        RegisterClassW(&type);
        // Plain on purpose, to leave its background to Media Center too
        type.lpfnWndProc = DefWindowProcW;
        type.lpszClassName = GroupClass;
        type.hbrBackground = (HBRUSH)(COLOR_BTNFACE + 1);
        RegisterClassW(&type);
        INITCOMMONCONTROLSEX controls = { sizeof controls, ICC_LISTVIEW_CLASSES | ICC_PROGRESS_CLASS | ICC_BAR_CLASSES | ICC_STANDARD_CLASSES };
        InitCommonControlsEx(&controls);

        RECT area;
        GetClientRect(parent, &area);
        window = CreateWindowExW(WS_EX_CONTROLPARENT, PanelClass, L"", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, area.right, area.bottom, parent, nullptr, module, nullptr);
        if (!window) { delete this; return nullptr; }
        HDC dc = GetDC(window);
        int dpi = GetDpiForWindow(window);
        scale = (dpi ? dpi : GetDeviceCaps(dc, LOGPIXELSX)) / 96.0;
        ReleaseDC(window, dc);
        auto makeFont = [&](int weight) { return CreateFontW(-Px(12), 0, 0, 0, weight, 0, 0, 0, DEFAULT_CHARSET, 0, 0, CLEARTYPE_QUALITY, 0, L"Segoe UI"); };
        font = makeFont(FW_NORMAL);
        bold = makeFont(FW_BOLD);
        SetWindowLongPtrW(window, GWLP_USERDATA, (LONG_PTR)this);
        Start();
        return window;
    }
};

HWND CreatePanel(HWND parent, HINSTANCE module, IDispatch* mediaCenter)
{
    return (new Panel(module, mediaCenter))->Open(parent);
}
