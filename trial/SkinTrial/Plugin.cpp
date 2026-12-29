// The ActiveX control that Media Center loads. It calls Init with its automation object, and the
// control then fills itself with the trial's panel.
#define _ATL_APARTMENT_THREADED
#define _USRDLL
#include "Panel.h"
#include <atlbase.h>
#include <atlcom.h>
#include <atlctl.h>
#include <string>

static const wchar_t ProgId[] = L"LyricsEditorSkinTrial.Panel";

class __declspec(uuid("6B1D1F0A-5C1E-4B0B-9A53-2F7C5B9E41D7")) TrialControl;

class TrialModule : public ATL::CAtlDllModuleT<TrialModule> {} module;
static HINSTANCE instance;

class ATL_NO_VTABLE TrialControl :
    public CComObjectRootEx<CComSingleThreadModel>,
    public CComCoClass<TrialControl, &__uuidof(TrialControl)>,
    public CComControl<TrialControl>,
    public IDispatch,
    public IPersistStreamInitImpl<TrialControl>,
    public IOleControlImpl<TrialControl>,
    public IOleObjectImpl<TrialControl>,
    public IOleInPlaceActiveObjectImpl<TrialControl>,
    public IViewObjectExImpl<TrialControl>,
    public IOleInPlaceObjectWindowlessImpl<TrialControl>
{
    CComPtr<IDispatch> mediaCenter;
    HWND panel = nullptr;

    void Open()
    {
        if (mediaCenter && m_hWnd && !panel)
            panel = CreatePanel(m_hWnd, instance, mediaCenter);
    }

public:
    TrialControl() { m_bWindowOnly = TRUE; }

    DECLARE_NO_REGISTRY()
    DECLARE_NOT_AGGREGATABLE(TrialControl)
    DECLARE_WND_CLASS_EX(L"LyricsEditorSkinTrialControl", CS_DBLCLKS, COLOR_BTNFACE)

    BEGIN_COM_MAP(TrialControl)
        COM_INTERFACE_ENTRY(IDispatch)
        COM_INTERFACE_ENTRY(IViewObjectEx)
        COM_INTERFACE_ENTRY(IViewObject2)
        COM_INTERFACE_ENTRY(IViewObject)
        COM_INTERFACE_ENTRY(IOleInPlaceObjectWindowless)
        COM_INTERFACE_ENTRY(IOleInPlaceObject)
        COM_INTERFACE_ENTRY2(IOleWindow, IOleInPlaceObjectWindowless)
        COM_INTERFACE_ENTRY(IOleInPlaceActiveObject)
        COM_INTERFACE_ENTRY(IOleControl)
        COM_INTERFACE_ENTRY(IOleObject)
        COM_INTERFACE_ENTRY(IPersistStreamInit)
        COM_INTERFACE_ENTRY2(IPersist, IPersistStreamInit)
    END_COM_MAP()

    BEGIN_PROP_MAP(TrialControl)
    END_PROP_MAP()

    BEGIN_MSG_MAP(TrialControl)
        MESSAGE_HANDLER(WM_CREATE, OnCreate)
        MESSAGE_HANDLER(WM_SIZE, OnSize)
        MESSAGE_HANDLER(WM_DESTROY, OnDestroy)
        CHAIN_MSG_MAP(CComControl<TrialControl>)
    END_MSG_MAP()

    DECLARE_VIEW_STATUS(VIEWSTATUS_SOLIDBKGND | VIEWSTATUS_OPAQUE)

    LRESULT OnCreate(UINT, WPARAM, LPARAM, BOOL&) { Open(); return 0; }
    LRESULT OnSize(UINT, WPARAM, LPARAM size, BOOL& handled)
    {
        if (panel) ::MoveWindow(panel, 0, 0, LOWORD(size), HIWORD(size), TRUE);
        handled = FALSE;
        return 0;
    }
    LRESULT OnDestroy(UINT, WPARAM, LPARAM, BOOL& handled)
    {
        panel = nullptr; // It goes with this window
        handled = FALSE;
        return 0;
    }

    HRESULT OnDraw(ATL_DRAWINFO&) { return S_OK; }

    // IDispatch, with the one method that Media Center calls
    STDMETHODIMP GetTypeInfoCount(UINT* count) override { *count = 0; return S_OK; }
    STDMETHODIMP GetTypeInfo(UINT, LCID, ITypeInfo**) override { return E_NOTIMPL; }
    STDMETHODIMP GetIDsOfNames(REFIID, LPOLESTR* names, UINT count, LCID, DISPID* ids) override
    {
        for (UINT i = 0; i < count; i++) ids[i] = DISPID_UNKNOWN;
        if (count != 1 || _wcsicmp(names[0], L"Init") != 0) return DISP_E_UNKNOWNNAME;
        ids[0] = 1;
        return S_OK;
    }
    STDMETHODIMP Invoke(DISPID id, REFIID, LCID, WORD kind, DISPPARAMS* parameters, VARIANT*, EXCEPINFO*, UINT*) override
    {
        if (id != 1 || !(kind & DISPATCH_METHOD)) return DISP_E_MEMBERNOTFOUND;
        if (parameters->cArgs != 1) return DISP_E_BADPARAMCOUNT;
        CComVariant object;
        HRESULT code = VariantCopyInd(&object, &parameters->rgvarg[0]);
        if (SUCCEEDED(code)) code = object.ChangeType(VT_DISPATCH);
        if (FAILED(code) || !object.pdispVal) return DISP_E_TYPEMISMATCH;
        mediaCenter = object.pdispVal;
        Open();
        return S_OK;
    }
};

OBJECT_ENTRY_AUTO(__uuidof(TrialControl), TrialControl)

extern "C" BOOL WINAPI DllMain(HINSTANCE dll, DWORD reason, LPVOID reserved)
{
    instance = dll;
    return module.DllMain(reason, reserved);
}

STDAPI DllCanUnloadNow() { return module.DllCanUnloadNow(); }
STDAPI DllGetClassObject(REFCLSID type, REFIID id, void** result) { return module.DllGetClassObject(type, id, result); }

static std::wstring ClassKey()
{
    wchar_t id[40];
    StringFromGUID2(__uuidof(TrialControl), id, 40);
    return std::wstring(L"Software\\Classes\\CLSID\\") + id;
}

static bool SetText(const std::wstring& key, const wchar_t* name, const std::wstring& value)
{
    return RegSetKeyValueW(HKEY_LOCAL_MACHINE, key.c_str(), name, REG_SZ, value.c_str(), (DWORD)(value.size() + 1) * 2) == ERROR_SUCCESS;
}

STDAPI DllRegisterServer()
{
    wchar_t path[MAX_PATH], id[40];
    GetModuleFileNameW(instance, path, MAX_PATH);
    StringFromGUID2(__uuidof(TrialControl), id, 40);
    std::wstring key = ClassKey(), name = std::wstring(L"Software\\Classes\\") + ProgId;
    bool done = SetText(key, nullptr, L"Lyrics Editor Skin Trial") && SetText(key + L"\\InprocServer32", nullptr, path) &&
        SetText(key + L"\\InprocServer32", L"ThreadingModel", L"Apartment") && SetText(key + L"\\ProgID", nullptr, ProgId) &&
        SetText(key + L"\\Control", nullptr, L"") && SetText(key + L"\\MiscStatus", nullptr, L"131473") &&
        SetText(name, nullptr, L"Lyrics Editor Skin Trial") && SetText(name + L"\\CLSID", nullptr, id);
    return done ? S_OK : SELFREG_E_CLASS;
}

STDAPI DllUnregisterServer()
{
    RegDeleteTreeW(HKEY_LOCAL_MACHINE, ClassKey().c_str());
    RegDeleteTreeW(HKEY_LOCAL_MACHINE, (std::wstring(L"Software\\Classes\\") + ProgId).c_str());
    return S_OK;
}
