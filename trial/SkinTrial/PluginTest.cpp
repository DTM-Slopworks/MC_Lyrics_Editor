// Loads the installed trial the way Media Center does, by its name, and closes it after a few seconds.
#include <atlbase.h>
#include <atlhost.h>
#include <iostream>
#include "StandIn.h"
#pragma comment(lib, "user32.lib")
#pragma comment(linker, "/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'\"")

CComModule _Module;

static void Run(DWORD time)
{
    MSG message;
    for (DWORD start = GetTickCount(); GetTickCount() - start < time; Sleep(10))
        while (PeekMessageW(&message, nullptr, 0, 0, PM_REMOVE)) { TranslateMessage(&message); DispatchMessageW(&message); }
}

static bool Check(HRESULT code, const char* step)
{
    if (FAILED(code)) std::cerr << step << " failed: 0x" << std::hex << code << std::endl;
    return SUCCEEDED(code);
}

int wmain()
{
    SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    if (!Check(OleInitialize(nullptr), "OleInitialize") || !AtlAxWinInit()) return 1;
    StandIn mediaCenter;
    HWND window = CreateWindowW(L"STATIC", L"Stand-in Media Center", WS_OVERLAPPEDWINDOW | WS_CLIPCHILDREN | WS_VISIBLE, 0, 0, 1000, 540, nullptr, nullptr, nullptr, nullptr);
    RECT area;
    GetClientRect(window, &area);
    HWND container = CreateWindowW(CAxWindow::GetWndClassName(), L"", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, area.right, area.bottom, window, nullptr, nullptr, nullptr);
    {
        CComPtr<IUnknown> control;
        CComPtr<IDispatch> plugin;
        CComVariant argument(static_cast<IDispatch*>(&mediaCenter));
        if (!Check(AtlAxCreateControlEx(L"LyricsEditorSkinTrial.Panel", container, nullptr, nullptr, &control), "Creating the plugin") ||
            !Check(control.QueryInterface(&plugin), "Getting its methods") || !Check(plugin.Invoke1(L"Init", &argument), "Init"))
            return 1;
    }
    Run(3000);
    // Switches the skin the way Media Center would, if the test uses the setting
    const wchar_t key[] = L"Software\\J. River\\Media Center 35\\Properties", next[] = L"Test Skin";
    bool switches = RegGetValueW(HKEY_CURRENT_USER, key, L"Standard View Skin", RRF_RT_REG_SZ, nullptr, nullptr, nullptr) == ERROR_SUCCESS;
    if (switches) RegSetKeyValueW(HKEY_CURRENT_USER, key, L"Standard View Skin", REG_SZ, next, sizeof next);
    if (switches) Run(3500);
    // Hidden and shown again, resized, then closed
    ShowWindow(container, SW_HIDE);
    Run(200);
    ShowWindow(container, SW_SHOW);
    MoveWindow(container, 0, 0, 300, 200, TRUE);
    Run(1200);
    DestroyWindow(window);
    Run(200);
    AtlAxWinTerm();
    OleUninitialize();
    std::cout << "Asked to skin " << mediaCenter.skinned << " windows, and switched skinning " << mediaCenter.switched << " times" << std::endl;
    return mediaCenter.skinned == (switches ? 40 : 20) && mediaCenter.switched == (switches ? 2 : 1) ? 0 : 1;
}
