// Answers the trial's calls the way Media Center would, with colors from the environment, for the tests.
// It says yes to every request to skin a window and skins nothing, because only Media Center can.
#pragma once
#include <windows.h>
#include <oleauto.h>
#include <cstdlib>

class StandIn : public IDispatch
{
public:
    int skinned = 0, switched = 0;
    STDMETHODIMP QueryInterface(REFIID id, void** result) override
    {
        *result = id == IID_IUnknown || id == IID_IDispatch ? this : nullptr;
        return *result ? S_OK : E_NOINTERFACE;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return 1; }
    STDMETHODIMP_(ULONG) Release() override { return 1; }
    STDMETHODIMP GetTypeInfoCount(UINT* count) override { *count = 0; return S_OK; }
    STDMETHODIMP GetTypeInfo(UINT, LCID, ITypeInfo**) override { return E_NOTIMPL; }
    STDMETHODIMP GetIDsOfNames(REFIID, LPOLESTR* names, UINT, LCID, DISPID* id) override
    {
        const wchar_t* known[] = { L"EnableSkinning", L"SkinWindow", L"GetSkinInfo", L"GetVersion", L"Version" };
        for (int i = 0; i < 5; i++)
            if (_wcsicmp(names[0], known[i]) == 0) { *id = i + 1; return S_OK; }
        return DISP_E_UNKNOWNNAME;
    }
    STDMETHODIMP Invoke(DISPID id, REFIID, LCID, WORD, DISPPARAMS* arguments, VARIANT* result, EXCEPINFO*, UINT*) override
    {
        if (id == 1) switched++;
        if (id == 2)
        {
            if (arguments->cArgs != 2 || !IsWindow((HWND)(LONG_PTR)arguments->rgvarg[1].lVal)) return E_INVALIDARG;
            skinned++;
        }
        if (id == 3)
        {
            // Eight hex colors in the order that main.xml has them: list, then tree
            const wchar_t* attributes[] = { L"BackColor", L"TextColor", L"SelectedBackColor", L"SelectedTextColor" };
            wchar_t colors[80] = L"";
            GetEnvironmentVariableW(L"STAND_IN_COLORS", colors, 80);
            result->vt = VT_I4;
            result->lVal = -1;
            for (int i = 0; i < 4; i++)
                if (_wcsicmp(arguments->rgvarg[0].bstrVal, attributes[i]) == 0 && wcslen(colors) == 55)
                {
                    long rgb = wcstol(colors + 7 * (i + (_wcsicmp(arguments->rgvarg[1].bstrVal, L"Tree") ? 0 : 4)), nullptr, 16);
                    result->lVal = RGB(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255);
                }
        }
        if (id == 4) { result->vt = VT_DISPATCH; result->pdispVal = this; }
        if (id == 5) { result->vt = VT_BSTR; result->bstrVal = SysAllocString(L"stand-in"); }
        return S_OK;
    }
};
