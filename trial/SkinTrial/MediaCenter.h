// The few things that the trial asks Media Center, through the object that it gives plugins.
#pragma once
#include <windows.h>
#include <oleauto.h>
#include <string>

class MediaCenter
{
    IDispatch* object;

    static HRESULT Call(IDispatch* on, const wchar_t* name, WORD kind, VARIANT* arguments, UINT count, VARIANT* result)
    {
        DISPID id;
        LPOLESTR text = const_cast<LPOLESTR>(name);
        HRESULT code = on->GetIDsOfNames(IID_NULL, &text, 1, LOCALE_USER_DEFAULT, &id);
        if (FAILED(code)) return code;
        DISPPARAMS parameters = { arguments, nullptr, count, 0 };
        return on->Invoke(id, IID_NULL, LOCALE_USER_DEFAULT, kind, &parameters, result, nullptr, nullptr);
    }

public:
    explicit MediaCenter(IDispatch* from) : object(from) { object->AddRef(); }
    ~MediaCenter() { object->Release(); }
    MediaCenter(const MediaCenter&) = delete;
    MediaCenter& operator=(const MediaCenter&) = delete;

    HRESULT EnableSkinning(bool on)
    {
        VARIANT argument;
        argument.vt = VT_I4;
        argument.lVal = on;
        return Call(object, L"EnableSkinning", DISPATCH_METHOD, &argument, 1, nullptr);
    }

    HRESULT SkinWindow(HWND window, bool on)
    {
        // Arguments go last to first. Window handles fit in 32 bits, even in 64-bit programs.
        VARIANT arguments[2];
        arguments[0].vt = VT_BOOL;
        arguments[0].boolVal = on ? VARIANT_TRUE : VARIANT_FALSE;
        arguments[1].vt = VT_I4;
        arguments[1].lVal = (LONG)(LONG_PTR)window;
        return Call(object, L"SkinWindow", DISPATCH_METHOD, arguments, 2, nullptr);
    }

    long GetSkinInfo(const wchar_t* item, const wchar_t* attribute)
    {
        VARIANT arguments[2], result;
        arguments[0].vt = arguments[1].vt = VT_BSTR;
        arguments[0].bstrVal = SysAllocString(attribute);
        arguments[1].bstrVal = SysAllocString(item);
        VariantInit(&result);
        long color = -1;
        if (SUCCEEDED(Call(object, L"GetSkinInfo", DISPATCH_METHOD, arguments, 2, &result)) && SUCCEEDED(VariantChangeType(&result, &result, 0, VT_I4)))
            color = result.lVal;
        VariantClear(&result);
        VariantClear(&arguments[0]);
        VariantClear(&arguments[1]);
        return color;
    }

    std::wstring Version()
    {
        VARIANT version, text;
        VariantInit(&version);
        VariantInit(&text);
        std::wstring answer = L"unknown";
        if (SUCCEEDED(Call(object, L"GetVersion", DISPATCH_METHOD, nullptr, 0, &version)) && version.vt == VT_DISPATCH && version.pdispVal &&
            SUCCEEDED(Call(version.pdispVal, L"Version", DISPATCH_PROPERTYGET, nullptr, 0, &text)) && text.vt == VT_BSTR && text.bstrVal)
            answer = text.bstrVal;
        VariantClear(&text);
        VariantClear(&version);
        return answer;
    }
};
