using Lively.Common.Helpers.Pinvoke;
using System;
using System.Drawing;

namespace Lively.Common.Helpers
{
    public static class InputUtil
    {
        static readonly IntPtr MK_LBUTTON = (IntPtr)0x0001;
        static readonly IntPtr MK_RBUTTON = (IntPtr)0x0002;
        static readonly IntPtr MK_MOVE = (IntPtr)0x0020;

        public static bool IsMouseButtonsSwapped { get; } =
            NativeMethods.GetSystemMetrics((int)NativeMethods.SystemMetric.SM_SWAPBUTTON) != 0;

        public static void MouseLeftButtonDown(IntPtr hwnd, int x, int y) =>
            ForwardMessageMouse(hwnd, x, y, (int)NativeMethods.WM.LBUTTONDOWN, MK_LBUTTON);

        public static void MouseLeftButtonUp(IntPtr hwnd, int x, int y) =>
            ForwardMessageMouse(hwnd, x, y, (int)NativeMethods.WM.LBUTTONUP, MK_LBUTTON);

        public static void MouseRightButtonDown(IntPtr hwnd, int x, int y) =>
            ForwardMessageMouse(hwnd, x, y, (int)NativeMethods.WM.RBUTTONDOWN, MK_RBUTTON);

        public static void MouseRightButtonUp(IntPtr hwnd, int x, int y) =>
            ForwardMessageMouse(hwnd, x, y, (int)NativeMethods.WM.RBUTTONUP, MK_RBUTTON);

        public static void MouseMove(IntPtr hwnd, int x, int y) =>
            ForwardMessageMouse(hwnd, x, y, (int)NativeMethods.WM.MOUSEMOVE, MK_MOVE);

        /// <summary>
        /// 将鼠标输入转发到活动/非活动窗口。
        /// </summary>
        /// <param name="hwnd">目标窗口句柄</param>
        /// <param name="x">光标位置 x</param>
        /// <param name="y">光标位置 y</param>
        /// <param name="msg">鼠标消息</param>
        /// <param name="wParam">附加消息参数</param>
        public static void ForwardMessageMouse(IntPtr hwnd, int x, int y, int msg, IntPtr wParam)
        {
            // 低字指定光标的 x 坐标，高字指定光标的 y 坐标。
            // 参考：https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-mousemove
            uint lParam = Convert.ToUInt32(y);
            lParam <<= 16;
            lParam |= Convert.ToUInt32(x);
            NativeMethods.PostMessageW(hwnd, msg, wParam, (UIntPtr)lParam);
        }

        /// <summary>
        /// 将按键输入转发到活动/非活动窗口。
        /// </summary>
        /// <param name="hwnd">目标窗口句柄</param>
        /// <param name="msg">按键消息</param>
        /// <param name="wParam">虚拟键码</param>
        /// <param name="scanCode">按键的 OEM 扫描码</param>
        /// <param name="isPressed">按键已按下</param>
        public static void ForwardMessageKeyboard(IntPtr hwnd, int msg, IntPtr wParam, int scanCode, bool isPressed)
        {
            //参考：
            // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-keydown
            // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-keyup
            uint lParam = 1u; //按下
            lParam |= (uint)scanCode << 16; //oem 码
            lParam |= 1u << 24; //扩展键
            lParam |= 0u << 29; //上下文代码；注意：Alt 组合键将无法工作
            /* 等同于：
             * lParam = isPressed ? (lParam |= 0u << 30) : (lParam |= 1u << 30); //前一个按键状态
             * lParam = isPressed ? (lParam |= 0u << 31) : (lParam |= 1u << 31); //转换状态
             */
            lParam = isPressed ? lParam : (lParam |= 3u << 30);
            NativeMethods.PostMessageW(hwnd, msg, wParam, (UIntPtr)lParam);
        }

        /// <summary>
        /// 将全局鼠标位置转换为单个显示器的局部坐标。
        /// </summary>
        public static Point ToMouseDisplayLocal(int x, int y, Rectangle displayBounds)
        {
            x += -1 * displayBounds.X;
            y += -1 * displayBounds.Y;
            return new Point(x, y);
        }

        /// <summary>
        /// 将全局鼠标位置转换为跨屏局部坐标。
        /// </summary>
        public static Point ToMouseSpanLocal(int x, int y, Rectangle virtualScreenBounds)
        {
            x -= virtualScreenBounds.Location.X;
            y -= virtualScreenBounds.Location.Y;
            return new Point(x, y);
        }
    }
}
