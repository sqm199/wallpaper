using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lively.Utility.Watchdog
{
    /// <summary>
    /// 当 Lively 主程序被任务管理器或其他程序终止时，结束外部应用程序类型的壁纸。
    /// <br>命令：</br>
    /// <br>ADD/RMV {pid} - 从监视列表中添加/移除程序。</br>
    /// <br>CLR - 清空监视列表。</br>
    /// </summary>
    public class Program
    {
        private static readonly List<int> activePrograms = new List<int>();

        static void Main(string[] args)
        {
            int parentProcessId;
            Process parentProcess;

            if (args.Length == 1)
            {
                try
                {
                    parentProcessId = Convert.ToInt32(args[0], 10);
                }
                catch
                {
                    //错误：转换为 int 失败
                    return;
                }
            }
            else
            {
                //"Incorrent no of arguments."
                return;
            }

            try
            {
                parentProcess = Process.GetProcessById(parentProcessId);
            }
            catch
            {
                //获取进程名称失败！
                return;
            }

            StdInListener();
            parentProcess.WaitForExit();

            foreach (var item in activePrograms)
            {
                try
                {
                    Process.GetProcessById(item).Kill();
                }
                catch { }
            }

            foreach (var item in Process.GetProcessesByName("Lively.UI.WinUI"))
            {
                try
                {
                    item.Kill();
                }
                catch { }
            }

            //强制刷新桌面。
            _ = SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, null, SPIF_UPDATEINIFILE);
        }


        /// <summary>
        /// 标准 I/O 重定向。
        /// </summary>
        private static async void StdInListener()
        {
            try
            {
                await Task.Run(async () =>
                {
                    while (true)
                    {
                        var msg = await Console.In.ReadLineAsync();
                        var args = msg.Split(' ');
                        if (args[0].Equals("CLR", StringComparison.OrdinalIgnoreCase))
                        {
                            activePrograms.Clear();
                        }
                        else if (args[0].Equals("ADD", StringComparison.OrdinalIgnoreCase))
                        {
                            if (int.TryParse(args[1], out int value))
                            {
                                activePrograms.Add(value);
                            }
                        }
                        else if (args[0].Equals("RMV", StringComparison.OrdinalIgnoreCase))
                        {
                            if (int.TryParse(args[1], out int value))
                            {
                                _ = activePrograms.Remove(value);
                            }
                        }
                    }
                });
            }
            catch { }
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.I4)]
        private static extern Int32 SystemParametersInfo(UInt32 uiAction, UInt32 uiParam, String pvParam, UInt32 fWinIni);
        private static UInt32 SPI_SETDESKWALLPAPER = 20;
        private static UInt32 SPIF_UPDATEINIFILE = 0x1;
    }
}
