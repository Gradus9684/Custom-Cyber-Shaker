using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class WindowController : MonoBehaviour
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, ref RECT lpRect);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport("user32.dll", EntryPoint = "SetWindowPos")]
    private static extern int SetWindowPos(IntPtr hwnd, IntPtr hwndInsertAfter, int x, int y, int cx, int cy, int uFlags);


    private const int GWL_STYLE = -16;
    private const int GWL_EXSTYLE = -20;
    private const uint WS_EX_TOPMOST = 0x00000008;
    private const uint WS_EX_LAYERED = 0x80000;
    private const uint WS_EX_TRANSPARENT = 0x20;
    private const uint LWA_ALPHA = 0x2;
    private const uint LWA_COLORKEY = 0x1;

    private const uint WS_POPUP = 0x80000000;
    private const uint WS_VISIBLE = 0x10000000;

    private const int SWP_FRAMECHANGED = 0x0020;
    private const int SWP_SHOWWINDOW = 0x0040;

    private IntPtr HWND_TOPMOST = new IntPtr(-1);
    private IntPtr HWND_NOTOPMOST = new IntPtr(-2);
    private IntPtr _hwnd;
    private int _originalStyle;
    private int _originalExStyle;

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    private RECT rect = new RECT();
    private Vector2 currentWindowPos;

    public static WindowController Instance;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _hwnd = GetActiveWindow();
        _originalStyle = GetWindowLong(_hwnd, GWL_STYLE);
        _originalExStyle = GetWindowLong(_hwnd, GWL_EXSTYLE);
    }

    public void EnableMouseThrough()
    {
        if (_hwnd == IntPtr.Zero) return;
        SetWindowLong(_hwnd, GWL_EXSTYLE, (uint)(_originalExStyle | WS_EX_LAYERED | WS_EX_TRANSPARENT));
    }

    public void DisableMouseThrough()
    {
        if (_hwnd == IntPtr.Zero) return;
        SetWindowLong(_hwnd, GWL_EXSTYLE, (uint)(_originalExStyle | WS_EX_LAYERED));
    }

    public void RestoreWindow()
    {
        if (_hwnd == IntPtr.Zero) return;
        MARGINS margins = new MARGINS()
        {
            cxLeftWidth = 0,
            cxRightWidth = 0,
            cyTopHeight = 0,
            cyBottomHeight = 0
        };
        GetWindowRect(_hwnd, ref rect);
        int fWidth = rect.Right - rect.Left;
        int fHeight = rect.Bottom - rect.Top;
        SetWindowLong(_hwnd, GWL_EXSTYLE, (uint)_originalExStyle);
        SetWindowLong(_hwnd, GWL_STYLE, (uint)_originalStyle);
        DwmExtendFrameIntoClientArea(_hwnd, ref margins);
        SetWindowPos(_hwnd, HWND_NOTOPMOST, rect.Left - 8, rect.Top - 32, fWidth + 16, fHeight + 40, SWP_FRAMECHANGED | SWP_SHOWWINDOW);
    }

    public void LaunchTransparent()
    {
        MARGINS margins = new MARGINS()
        {
            cxLeftWidth = -1 
        };
        GetWindowRect(_hwnd, ref rect);
        int fWidth = rect.Right - rect.Left;
        int fHeight = rect.Bottom - rect.Top;
        SetWindowLong(_hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);
        DwmExtendFrameIntoClientArea(_hwnd, ref margins);
        SetWindowPos(_hwnd, HWND_TOPMOST, rect.Left + 8, rect.Top + 32, fWidth - 16, fHeight - 40, SWP_FRAMECHANGED | SWP_SHOWWINDOW); 
    }
}
