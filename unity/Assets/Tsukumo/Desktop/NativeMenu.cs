#if UNITY_STANDALONE_WIN
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace Tsukumo.Desktop
{
    // An ordinary Windows pop-up menu at the mouse. Windows stops the thread
    // that shows a menu until it closes, so it gets a thread of its own and the
    // character keeps moving meanwhile.
    public sealed class NativeMenu
    {
        struct Item { public string text; public bool ticked; public NativeMenu submenu; public Action chosen; }

        readonly List<Item> items = new List<Item>();
        static volatile bool open;
        static Action picked;

        public void Add(string text, Action chosen, bool ticked = false) =>
            items.Add(new Item { text = text, chosen = chosen, ticked = ticked });
        public void Add(string text, NativeMenu submenu) => items.Add(new Item { text = text, submenu = submenu });
        public void AddLine() => items.Add(new Item());

        // Does nothing while another menu is still open.
        public void Open()
        {
            if (open) return;
            open = true;
            new Thread(Run) { IsBackground = true }.Start();
        }

        // Call every frame: runs what was chosen, on the main thread.
        public static void RunChosen() => Interlocked.Exchange(ref picked, null)?.Invoke();

        void Run()
        {
            IntPtr owner = IntPtr.Zero, menu = IntPtr.Zero;
            try
            {
                SetThreadDpiAwarenessContext(PerMonitorAwareV2);
                // The menu needs a window of the same thread. This one has no size,
                // so nobody sees it.
                owner = CreateWindowEx(WS_EX_TOOLWINDOW | WS_EX_TOPMOST, "STATIC", "", WS_POPUP | WS_VISIBLE,
                    0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                var actions = new List<Action>();
                menu = Create(actions);
                GetCursorPos(out Point p);
                // Without these two the menu would not close on a click elsewhere or on Esc.
                SetForegroundWindow(owner);
                SetFocus(owner);
                int number = TrackPopupMenuEx(menu, TPM_RETURNCMD | TPM_RIGHTBUTTON, p.x, p.y, owner, IntPtr.Zero);
                if (number > 0) Interlocked.Exchange(ref picked, actions[number - 1]);
            }
            finally
            {
                if (menu != IntPtr.Zero) DestroyMenu(menu); // includes the submenus
                if (owner != IntPtr.Zero) DestroyWindow(owner);
                open = false;
            }
        }

        // The number of an entry is its place in the list of actions, plus one.
        IntPtr Create(List<Action> actions)
        {
            IntPtr menu = CreatePopupMenu();
            foreach (Item item in items)
            {
                if (item.submenu != null)
                    AppendMenu(menu, MF_POPUP, item.submenu.Create(actions), item.text);
                else if (item.text == null)
                    AppendMenu(menu, MF_SEPARATOR, IntPtr.Zero, null);
                else
                {
                    actions.Add(item.chosen);
                    AppendMenu(menu, item.ticked ? MF_CHECKED : 0, new IntPtr(actions.Count), item.text);
                }
            }
            return menu;
        }

        const uint MF_CHECKED = 0x8, MF_POPUP = 0x10, MF_SEPARATOR = 0x800;
        const uint TPM_RIGHTBUTTON = 0x2, TPM_RETURNCMD = 0x100;
        const uint WS_POPUP = 0x80000000, WS_VISIBLE = 0x10000000, WS_EX_TOPMOST = 0x8, WS_EX_TOOLWINDOW = 0x80;
        static readonly IntPtr PerMonitorAwareV2 = new IntPtr(-4);

        [StructLayout(LayoutKind.Sequential)] struct Point { public int x, y; }

        [DllImport("user32.dll")] static extern IntPtr CreatePopupMenu();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool AppendMenu(IntPtr menu, uint flags, IntPtr id, string text);
        [DllImport("user32.dll")] static extern int TrackPopupMenuEx(IntPtr menu, uint flags, int x, int y, IntPtr window, IntPtr options);
        [DllImport("user32.dll")] static extern bool DestroyMenu(IntPtr menu);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateWindowEx(uint extended, string type, string name, uint style, int x, int y,
            int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr data);
        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr window);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
        [DllImport("user32.dll")] static extern IntPtr SetFocus(IntPtr window);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out Point point);
        [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    }
}
#endif
