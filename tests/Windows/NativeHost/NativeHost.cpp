// Loads Lyrics Editor the way Media Center does: a native program that creates the plugin by its
// ProgID, hosts it as an ActiveX control, calls Init, and runs its own message loop.
// While it runs, it obeys single words written to command.txt in FAKE_MC_FOLDER: hide, show, close.
#include <atlbase.h>
#include <atlhost.h>
#include <fstream>
#include <iostream>
#include <string>

#pragma comment(lib, "user32.lib")

CComModule _Module;
static HWND container;

// The stand-in Media Center is written in .NET, and .NET would hand its objects straight to the plugin.
// This stands between them, so the plugin gets native objects and calls them as it does Media Center's.
class Native : public IDispatch
{
    CComPtr<IDispatch> inner;
    LONG references = 1;

public:
    explicit Native(IDispatch* object) : inner(object) {}
    virtual ~Native() {}

    STDMETHODIMP QueryInterface(REFIID id, void** result) override
    {
        *result = id == IID_IUnknown || id == IID_IDispatch ? this : nullptr;
        if (!*result) return E_NOINTERFACE;
        AddRef();
        return S_OK;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return InterlockedIncrement(&references); }
    STDMETHODIMP_(ULONG) Release() override
    {
        LONG left = InterlockedDecrement(&references);
        if (!left) delete this;
        return left;
    }
    STDMETHODIMP GetTypeInfoCount(UINT* count) override { return inner->GetTypeInfoCount(count); }
    STDMETHODIMP GetTypeInfo(UINT index, LCID locale, ITypeInfo** info) override { return inner->GetTypeInfo(index, locale, info); }
    STDMETHODIMP GetIDsOfNames(REFIID id, LPOLESTR* names, UINT count, LCID locale, DISPID* ids) override { return inner->GetIDsOfNames(id, names, count, locale, ids); }
    STDMETHODIMP Invoke(DISPID member, REFIID id, LCID locale, WORD flags, DISPPARAMS* arguments, VARIANT* result, EXCEPINFO* error, UINT* wrong) override
    {
        HRESULT code = inner->Invoke(member, id, locale, flags, arguments, result, error, wrong);
        if (SUCCEEDED(code) && result && result->vt == VT_DISPATCH && result->pdispVal)
        {
            IDispatch* object = result->pdispVal;
            result->pdispVal = new Native(object);
            object->Release();
        }
        return code;
    }
};

static LRESULT CALLBACK WindowProc(HWND window, UINT message, WPARAM w, LPARAM l)
{
    if (message == WM_SIZE && container)
        MoveWindow(container, 0, 0, LOWORD(l), HIWORD(l), TRUE);
    if (message == WM_DESTROY)
        PostQuitMessage(0);
    if (message == WM_TIMER)
    {
        wchar_t folder[MAX_PATH] = L"";
        GetEnvironmentVariableW(L"FAKE_MC_FOLDER", folder, MAX_PATH);
        std::wstring path = std::wstring(folder) + L"\\command.txt";
        std::string command;
        { std::ifstream file(path); file >> command; }
        if (!command.empty())
        {
            DeleteFileW(path.c_str());
            // Media Center hides and closes the window around the plugin, not the plugin itself
            if (command == "hide") ShowWindow(container, SW_HIDE);
            if (command == "show") ShowWindow(container, SW_SHOW);
            if (command == "close") DestroyWindow(window);
        }
        return 0;
    }
    return DefWindowProcW(window, message, w, l);
}

static bool Check(HRESULT result, const char* step)
{
    if (SUCCEEDED(result))
        return true;
    std::cerr << step << " failed: 0x" << std::hex << result << std::endl;
    return false;
}

int wmain()
{
    SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    if (!Check(OleInitialize(nullptr), "OleInitialize") || !AtlAxWinInit())
        return 1;

    WNDCLASSW type = {};
    type.lpfnWndProc = WindowProc;
    type.hInstance = GetModuleHandleW(nullptr);
    type.lpszClassName = L"FakeMediaCenterWindow";
    type.hCursor = LoadCursor(nullptr, IDC_ARROW);
    RegisterClassW(&type);
    HWND window = CreateWindowW(type.lpszClassName, L"Stand-in Media Center", WS_OVERLAPPEDWINDOW | WS_CLIPCHILDREN | WS_VISIBLE, 0, 0, 1020, 740, nullptr, nullptr, type.hInstance, nullptr);

    RECT area;
    GetClientRect(window, &area);
    container = CreateWindowW(CAxWindow::GetWndClassName(), L"", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, area.right, area.bottom, window, nullptr, type.hInstance, nullptr);

    {
        CComPtr<IUnknown> control;
        CComPtr<IDispatch> plugin, mediaCenter;
        if (!Check(AtlAxCreateControlEx(L"LyricsEditor_MCPlugin.CSLyricsEditor", container, nullptr, nullptr, &control), "Creating the plugin") ||
            !Check(control.QueryInterface(&plugin), "Getting the plugin's methods") ||
            !Check(mediaCenter.CoCreateInstance(L"LyricsEditorTests.FakeMediaCenter"), "Creating the stand-in"))
            return 1;
        CComPtr<IDispatch> native;
        native.Attach(new Native(mediaCenter));
        CComVariant argument(native);
        if (!Check(plugin.Invoke1(L"Init", &argument), "Init"))
            return 1;
    }
    std::cout << "running" << std::endl;

    SetTimer(window, 1, 100, nullptr);
    MSG message;
    while (GetMessageW(&message, nullptr, 0, 0) > 0)
    {
        TranslateMessage(&message);
        DispatchMessageW(&message);
    }
    AtlAxWinTerm();
    OleUninitialize();
    std::cout << "closed" << std::endl;
    return 0;
}
