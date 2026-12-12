using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AutumnBox.GUI.Services.Impl.OS
{
    static class HelpButtonHelper
    {
        private const uint WS_EX_CONTEXTHELP = 0x00000400;
        private const uint WS_MINIMIZEBOX = 0x00020000;
        private const uint WS_MAXIMIZEBOX = 0x00010000;
        private const int GWL_STYLE = -16;
        private const int GWL_EXSTYLE = -20;
        private const int GWLP_WNDPROC = -4;
        private const int SWP_NOSIZE = 0x0001;
        private const int SWP_NOMOVE = 0x0002;
        private const int SWP_NOZORDER = 0x0004;
        private const int SWP_FRAMECHANGED = 0x0020;
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_CONTEXTHELP = 0xF180;

        private delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        // 静态字段持有委托引用,防止被 GC 回收导致原生回调崩溃
        private static readonly WndProcDelegate hookProc = HookProc;
        private static readonly Dictionary<IntPtr, (IntPtr Prev, Action Handler)> hooks =
            new Dictionary<IntPtr, (IntPtr, Action)>();

        public static void EnableHelpButton(this Window window, Action onClickAction)
        {
            if (window == null)
            {
                throw new ArgumentNullException(nameof(window));
            }

            if (onClickAction == null)
            {
                throw new ArgumentNullException(nameof(onClickAction));
            }
            IntPtr hwnd = window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
            if (hwnd == IntPtr.Zero) return;
            uint styles = NativeMethods.GetWindowLong(hwnd, GWL_STYLE);
            styles &= 0xFFFFFFFF ^ (WS_MINIMIZEBOX | WS_MAXIMIZEBOX);
            NativeMethods.SetWindowLong(hwnd, GWL_STYLE, styles);
            styles = NativeMethods.GetWindowLong(hwnd, GWL_EXSTYLE);
            styles |= WS_EX_CONTEXTHELP;
            NativeMethods.SetWindowLong(hwnd, GWL_EXSTYLE, styles);
            NativeMethods.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
            if (hooks.ContainsKey(hwnd))
            {
                hooks[hwnd] = (hooks[hwnd].Prev, onClickAction);
            }
            else
            {
                var prev = NativeMethods.SetWindowLongPtr(hwnd, GWLP_WNDPROC,
                    Marshal.GetFunctionPointerForDelegate(hookProc));
                hooks[hwnd] = (prev, onClickAction);
            }
        }

        private static IntPtr HookProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == WM_SYSCOMMAND && ((int)wParam & 0xFFF0) == SC_CONTEXTHELP)
            {
                if (hooks.TryGetValue(hwnd, out var entry))
                {
                    entry.Handler();
                }
                return IntPtr.Zero;
            }
            if (hooks.TryGetValue(hwnd, out var prevEntry) && prevEntry.Prev != IntPtr.Zero)
            {
                return NativeMethods.CallWindowProc(prevEntry.Prev, hwnd, msg, wParam, lParam);
            }
            return NativeMethods.DefWindowProc(hwnd, msg, wParam, lParam);
        }
    }
}
