using Lively.Common.Helpers.Pinvoke;
using System;

namespace Lively.Common.Helpers
{
    public static class DpiUtil
    {
        /// <summary>
        /// 尝试获取指定显示器的 DPI 缩放因子。
        /// 如果当前线程未运行在 Per-Monitor DPI 感知上下文中，此方法将失败。
        /// </summary>
        public static bool TryGetDisplayScale(IntPtr hmonitor, out double scale)
        {
            scale = 1d;

            // 只有调用进程具有 DPI_AWARENESS_PER_MONITOR_AWARE 时，GetDpiForMonitor 或 GetDpiForWindow 才能正常工作。
            // 参考：https://learn.microsoft.com/en-us/windows/win32/api/shellscalingapi/nf-shellscalingapi-getdpiformonitor
            if (GetThreadDpiAwareness() != NativeMethods.DPI_AWARENESS.PER_MONITOR_AWARE)
                return false;

            if (NativeMethods.GetDpiForMonitor(hmonitor,
                NativeMethods.MonitorDpiType.MDT_Effective_DPI,
                out uint dpiX,
                out _) == 0)
            {
                scale = dpiX / 96d;
                return true;
            }
            return false;
        }

        public static bool TryGetWindowScale(IntPtr hwnd, out double scale)
        {
            scale = 1d;

            // 只有调用进程具有 DPI_AWARENESS_PER_MONITOR_AWARE 时，GetDpiForMonitor 或 GetDpiForWindow 才能正常工作。
            // 参考：https://learn.microsoft.com/en-us/windows/win32/api/shellscalingapi/nf-shellscalingapi-getdpiformonitor
            if (GetThreadDpiAwareness() != NativeMethods.DPI_AWARENESS.PER_MONITOR_AWARE)
                return false;

            var dpi = NativeMethods.GetDpiForWindow(hwnd);
            if (dpi != 0)
            {
                scale = dpi / 96d;
                return true;
            }
            return false;
        }

        public static NativeMethods.DPI_AWARENESS GetThreadDpiAwareness()
        {
            var context = NativeMethods.GetThreadDpiAwarenessContext();
            return NativeMethods.GetAwarenessFromDpiAwarenessContext(context);
        }
    }
}
