#if UNITY_STANDALONE_WIN
using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace Tsukumo.Desktop
{
    // Thin wrapper over the Win32 calls that turn the player window into a
    // borderless, see-through, always-on-top one. All values are real pixels.
    public sealed class NativeWindow
    {
        readonly IntPtr handle;
        bool clickThrough;

        NativeWindow(IntPtr handle) { this.handle = handle; }

        // Call from the main thread: the player window belongs to it.
        public static NativeWindow FindPlayer()
        {
            IntPtr found = IntPtr.Zero;
            var name = new StringBuilder(64);
            EnumProc visit = (window, _) =>
            {
                GetClassName(window, name, name.Capacity);
                if (name.ToString() != "UnityWndClass") return true;
                found = window;
                return false;
            };
            EnumThreadWindows(GetCurrentThreadId(), visit, IntPtr.Zero);
            GC.KeepAlive(visit);
            return found == IntPtr.Zero ? null : new NativeWindow(found);
        }

        public void MakeTransparent()
        {
            SetWindowLong(handle, GWL_STYLE, WS_POPUP | WS_VISIBLE);
            long extended = GetWindowLong(handle, GWL_EXSTYLE).ToInt64();
            SetWindowLong(handle, GWL_EXSTYLE, extended | WS_EX_LAYERED);
            SetLayeredWindowAttributes(handle, 0, 255, LWA_ALPHA);
            // A margin of -1 makes the whole window use the picture's own alpha.
            var margins = new Margins { left = -1, right = -1, top = -1, bottom = -1 };
            DwmExtendFrameIntoClientArea(handle, ref margins);
        }

        // Also puts the window above normal ones, without taking the focus.
        public void Place(RectInt area)
        {
            SetWindowPos(handle, HWND_TOPMOST, area.x, area.y, area.width, area.height,
                SWP_NOACTIVATE | SWP_FRAMECHANGED | SWP_SHOWWINDOW);
        }

        public RectInt Area
        {
            get
            {
                GetWindowRect(handle, out Rect r);
                return new RectInt(r.left, r.top, r.right - r.left, r.bottom - r.top);
            }
        }

        public bool IsTopmost =>
            (GetWindowLong(handle, GWL_EXSTYLE).ToInt64() & WS_EX_TOPMOST) != 0;

        // While on, the mouse passes to whatever is behind this window.
        public void SetClickThrough(bool on)
        {
            if (clickThrough == on) return;
            clickThrough = on;
            long extended = GetWindowLong(handle, GWL_EXSTYLE).ToInt64();
            extended = on ? extended | WS_EX_TRANSPARENT : extended & ~WS_EX_TRANSPARENT;
            SetWindowLong(handle, GWL_EXSTYLE, extended);
        }

        // False when another window covers this one at that point.
        public bool IsFrontAt(Vector2Int point) =>
            WindowFromPoint(new Point { x = point.x, y = point.y }) == handle;

        public static bool TryGetCursor(out Vector2Int position)
        {
            bool ok = GetCursorPos(out Point p);
            position = new Vector2Int(p.x, p.y);
            return ok;
        }

        // Read directly because a click-through window gets no mouse messages.
        public static bool PrimaryButtonDown => IsDown(Swapped ? VK_RBUTTON : VK_LBUTTON);
        public static bool SecondaryButtonDown => IsDown(Swapped ? VK_LBUTTON : VK_RBUTTON);

        static bool Swapped => GetSystemMetrics(SM_SWAPBUTTON) != 0;
        static bool IsDown(int key) => (GetAsyncKeyState(key) & 0x8000) != 0;

        // Main screen without the taskbar.
        public static RectInt WorkArea
        {
            get
            {
                var r = new Rect();
                SystemParametersInfo(SPI_GETWORKAREA, 0, ref r, 0);
                return new RectInt(r.left, r.top, r.right - r.left, r.bottom - r.top);
            }
        }

        const int GWL_STYLE = -16, GWL_EXSTYLE = -20;
        const long WS_POPUP = 0x80000000L, WS_VISIBLE = 0x10000000L;
        const long WS_EX_TOPMOST = 0x8, WS_EX_TRANSPARENT = 0x20, WS_EX_LAYERED = 0x80000;
        const uint LWA_ALPHA = 2;
        const uint SWP_NOACTIVATE = 0x10, SWP_FRAMECHANGED = 0x20, SWP_SHOWWINDOW = 0x40;
        const int SM_SWAPBUTTON = 23, VK_LBUTTON = 1, VK_RBUTTON = 2;
        const uint SPI_GETWORKAREA = 0x30;
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)] struct Margins { public int left, right, top, bottom; }
        [StructLayout(LayoutKind.Sequential)] struct Rect { public int left, top, right, bottom; }
        [StructLayout(LayoutKind.Sequential)] struct Point { public int x, y; }
        delegate bool EnumProc(IntPtr window, IntPtr data);

        static IntPtr GetWindowLong(IntPtr window, int index) => GetWindowLongPtr(window, index);
        static void SetWindowLong(IntPtr window, int index, long value) =>
            SetWindowLongPtr(window, index, new IntPtr(value));

        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint thread, EnumProc visit, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr window, StringBuilder name, int size);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetWindowLongPtr(IntPtr window, int index);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetWindowLongPtr(IntPtr window, int index, IntPtr value);
        [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr window, uint key, byte alpha, uint flags);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out Rect rect);
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point point);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out Point point);
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
        [DllImport("user32.dll")] static extern int GetSystemMetrics(int index);
        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")] static extern bool SystemParametersInfo(uint action, uint size, ref Rect rect, uint flags);
        [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr window, ref Margins margins);
    }
}
#endif
