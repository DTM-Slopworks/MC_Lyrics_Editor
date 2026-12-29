// Reads a Media Center skin straight from its folder (main.xml and pictures) and draws its parts.
#pragma once
#include <windows.h>
#include <objidl.h>
#include <algorithm>
#include <map>
#include <memory>
#include <string>
#include <vector>
using std::max;
using std::min;
#include <gdiplus.h>

struct Node
{
    std::string tag;
    std::vector<std::pair<std::string, std::string>> attributes;
    std::vector<Node> children;

    std::string Get(const char* name, const char* missing = "") const;
    const Node* Child(const char* childTag, const char* name = nullptr) const;
};

// States are in the order that skins keep them in
enum State { Normal, Over, Pressed, Disabled };

class Skin
{
public:
    std::wstring name;

    static std::unique_ptr<Skin> Load(const std::wstring& folder, const std::wstring& name);

    // A path like "FRAME/Edit/Background"
    const Node* Find(const char* path) const;
    // Colors are COLORREFs, or -1 where the skin has none
    long Color(const char* path, const char* attribute) const;
    bool Has(const char* path) const { return Part(path) != nullptr; }
    SIZE Size(const char* path, double scale) const;
    // Draws one of the pictures in a strip. False if the skin has no such part.
    bool Draw(Gdiplus::Graphics& target, const char* path, int image, RECT to, double scale) const;

private:
    struct Picture
    {
        std::unique_ptr<Gdiplus::Bitmap> bitmap;
        std::vector<int> columns, rows; // Widths in the picture, with -1 for the ones that stretch
        std::string modes;
        int images = 1;
        double scale = 1;
    };
    Node root;
    std::wstring folder;
    mutable std::map<std::string, std::unique_ptr<Picture>> pictures;

    const Picture* Part(const char* path) const;
};
