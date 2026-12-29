#pragma once
#include <windows.h>

// Makes the window that compares the ways of skinning. It deletes itself with its window.
HWND CreatePanel(HWND parent, HINSTANCE module, IDispatch* mediaCenter);
