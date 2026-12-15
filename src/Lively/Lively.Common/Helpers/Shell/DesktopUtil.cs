using System;
using Lively.Common.Helpers.Pinvoke;

namespace Lively.Common.Helpers.Shell
{
    public static class DesktopUtil
    {
        public static bool GetDesktopIconVisibility()
        {
            NativeMethods.SHELLSTATE state = new NativeMethods.SHELLSTATE();
            NativeMethods.SHGetSetSettings(ref state, NativeMethods.SSF.SSF_HIDEICONS, false); //获取状态
            return !state.fHideIcons;
        }

        //参考：https://stackoverflow.com/questions/6402834/how-to-hide-desktop-icons-programmatically/
        public static void SetDesktopIconVisibility(bool isVisible)
        {
            // SHGetSetSettings(ref state, NativeMethods.SSF.SSF_HIDEICONS, true) 在 Windows 10 中不起作用。
            if (GetDesktopIconVisibility() ^ isVisible)
                NativeMethods.SendMessage(GetDesktopSHELLDLL_DefView(), (int)NativeMethods.WM.COMMAND, (IntPtr)0x7402, IntPtr.Zero);
        }

        /// <summary>
        /// 获取 Program Manager。
        /// </summary>
        public static IntPtr GetProgman()
        {
            return NativeMethods.FindWindow("Progman", null);
        }

        /// <summary>
        /// 获取承载桌面图标（SHELLDLL_DefView）的原始 WorkerW 窗口。
        /// </summary>
        public static IntPtr GetDesktopWorkerW()
        {
            var progman = GetProgman();
            var workerWOrig = IntPtr.Zero;
            var folderView = NativeMethods.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (folderView == IntPtr.Zero)
            {
                //如果桌面不在 Progman 下，则遍历 WorkerW 句柄并找到正确的那个
                do
                {
                    workerWOrig = NativeMethods.FindWindowEx(NativeMethods.GetDesktopWindow(), workerWOrig, "WorkerW", null);
                    folderView = NativeMethods.FindWindowEx(workerWOrig, IntPtr.Zero, "SHELLDLL_DefView", null);
                } while (folderView == IntPtr.Zero && workerWOrig != IntPtr.Zero);
            }
            /// 较新版本的 Windows 11（带有分层 ShellView。）
            return workerWOrig != IntPtr.Zero ? workerWOrig : progman;
        }

        public static IntPtr GetDesktopSHELLDLL_DefView()
        {
            var hShellViewWin = IntPtr.Zero;
            var hWorkerW = IntPtr.Zero;

            var hProgman = NativeMethods.FindWindow("Progman", "Program Manager");
            var hDesktopWnd = NativeMethods.GetDesktopWindow();

            // 如果找到主 Program Manager 窗口
            if (hProgman != IntPtr.Zero)
            {
                // 获取并加载包含图标的主 List view 窗口。
                hShellViewWin = NativeMethods.FindWindowEx(hProgman, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (hShellViewWin == IntPtr.Zero)
                {
                    // 当此操作失败时（图片旋转已开启），则查找 WorkerW 窗口列表以获取
                    // 正确的桌面列表句柄。
                    // 由于可能存在多个 WorkerW 窗口，需遍历所有窗口以找到正确的那个
                    do
                    {
                        hWorkerW = NativeMethods.FindWindowEx(hDesktopWnd, hWorkerW, "WorkerW", null);
                        hShellViewWin = NativeMethods.FindWindowEx(hWorkerW, IntPtr.Zero, "SHELLDLL_DefView", null);
                    } while (hShellViewWin == IntPtr.Zero && hWorkerW != IntPtr.Zero);
                }
            }
            return hShellViewWin;
        }
    }
}
