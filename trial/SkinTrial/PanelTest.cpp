// Shows the trial in an ordinary window for a few seconds. It needs only a C++ compiler, so it also
// builds with MinGW and runs in Wine.
#include "Panel.h"
#include "StandIn.h"

int main()
{
    OleInitialize(nullptr);
    StandIn mediaCenter;
    HWND window = CreateWindowW(L"STATIC", L"Skin trial", WS_OVERLAPPEDWINDOW | WS_CLIPCHILDREN | WS_VISIBLE, 0, 0, 1100, 540, nullptr, nullptr, nullptr, nullptr);
    CreatePanel(window, GetModuleHandleW(nullptr), &mediaCenter);
    DWORD end = GetTickCount() + 4000;
    MSG message;
    while (GetTickCount() < end)
    {
        while (PeekMessageW(&message, nullptr, 0, 0, PM_REMOVE)) { TranslateMessage(&message); DispatchMessageW(&message); }
        Sleep(10);
    }
    DestroyWindow(window);
    return mediaCenter.skinned == 20 && mediaCenter.switched == 1 ? 0 : 1;
}
