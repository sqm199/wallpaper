using Lively.Common.Helpers.Pinvoke;
using Lively.Models.Enums;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Lively.Common.Extensions
{
    public static class ProcessExtensions
    {
        /// <summary>
        /// 搜索已启动程序窗口的功能。
        /// </summary>
        public static async Task<IntPtr> WaitForProcesWindow(this Process proc, int timeOut, CancellationToken ct, bool nativeSearch = false)
        {
            if (proc == null)
                return IntPtr.Zero;

            proc.Refresh();
            //等待程序消息循环准备就绪（GUI 不一定已就绪。）
            while (proc.WaitForInputIdle(-1) != true)
                ct.ThrowIfCancellationRequested();

            IntPtr wHWND = IntPtr.Zero;
            //查找进程窗口。
            for (int i = 0; i < timeOut && proc.HasExited == false; i++)
            {
                ct.ThrowIfCancellationRequested();
                if (!IntPtr.Equals((wHWND = GetProcessWindow(proc, nativeSearch)), IntPtr.Zero))
                    break;
                await Task.Delay(1, ct);
            }
            return wHWND;
        }

        public static async Task<IntPtr> WaitForProcessOrGameWindow(this Process proc, WallpaperType type, int timeOut, CancellationToken ct, bool nativeSearch = false)
        {
            if (proc == null)
            {
                return IntPtr.Zero;
            }

            proc.Refresh();
            //等待程序消息循环准备就绪（GUI 不一定已就绪。）
            while (proc.WaitForInputIdle(-1) != true)
            {
                ct.ThrowIfCancellationRequested();
            }

            IntPtr wHWND = IntPtr.Zero;
            if (type == WallpaperType.godot)
            {
                for (int i = 0; i < timeOut && proc.HasExited == false; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    //todo: 验证窗口的 pid。
                    wHWND = NativeMethods.FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Engine", null);
                    if (!IntPtr.Equals(wHWND, IntPtr.Zero))
                        break;
                    await Task.Delay(1, ct);
                }
                return wHWND;
            }

            //查找进程窗口。
            for (int i = 0; i < timeOut && proc.HasExited == false; i++)
            {
                ct.ThrowIfCancellationRequested();
                if (!IntPtr.Equals((wHWND = proc.GetProcessWindow(nativeSearch)), IntPtr.Zero))
                    break;
                await Task.Delay(1, ct);
            }

            //Unity 的播放器设置对话框（如果存在。）
            IntPtr cHWND = NativeMethods.FindWindowEx(wHWND, IntPtr.Zero, "Button", "Play!");
            if (!IntPtr.Equals(cHWND, IntPtr.Zero))
            {
                //模拟点击 Play! 按钮。（Unity 配置窗口）
                NativeMethods.SendMessage(cHWND, NativeMethods.BM_CLICK, IntPtr.Zero, IntPtr.Zero);
                //刷新中..
                wHWND = IntPtr.Zero;
                await Task.Delay(1, ct);

                //搜索 Unity 主窗口。
                for (int i = 0; i < timeOut && proc.HasExited == false; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    if (!IntPtr.Equals((wHWND = proc.GetProcessWindow(nativeSearch)), IntPtr.Zero))
                    {
                        break;
                    }
                    await Task.Delay(1, ct);
                }
            }
            return wHWND;
        }

        /// <summary>
        /// 获取进程的窗口句柄。
        /// </summary>
        /// <param name="proc">要搜索的进程。</param>
        /// <param name="nativeSearch">使用 win32 方法查找窗口。</param>
        /// <returns></returns>
        public static IntPtr GetProcessWindow(this Process proc, bool nativeSearch = false)
        {
            if (proc == null)
                return IntPtr.Zero;

            if (nativeSearch)
            {
                return FindWindowByProcessId(proc.Id);
            }
            else
            {
                proc.Refresh();
                //问题（.net core）MainWindowHandle 为零：https://github.com/dotnet/runtime/issues/32690
                return proc.MainWindowHandle;
            }
        }

        private static IntPtr FindWindowByProcessId(int pid)
        {
            IntPtr HWND = IntPtr.Zero;
            NativeMethods.EnumWindows(new NativeMethods.EnumWindowsProc((tophandle, topparamhandle) =>
            {
                _ = NativeMethods.GetWindowThreadProcessId(tophandle, out int cur_pid);
                if (cur_pid == pid)
                {
                    if (NativeMethods.IsWindowVisible(tophandle))
                    {
                        HWND = tophandle;
                        return false;
                    }
                }

                return true;
            }), IntPtr.Zero);

            return HWND;
        }
    }
}
