using Lively.Utility.Screensaver.Com;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace Lively.Utility.Screensaver
{
    /// <summary>
    /// 轻量版屏幕保护程序启动器。
    /// 我们依赖已安装的应用与正在运行的实例进行通信。
    /// 低依赖库和 .NET framework 确保最终构建体积仅有几 KB。
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // 由于此实用程序和屏幕保护程序是不同的应用程序，无法在受限的锁屏区域显示屏幕保护程序。
            if (IsSystemLocked())
                return;

            var mutexName = "LIVELY:DESKTOPWALLPAPERSYSTEM";
            var installerGuid = "{E3E43E1B-DEC8-44BF-84A6-243DBA3F2CB1}";
            var packageFamilyName = "12030rocksdanister.LivelyWallpaper_97hta09mmv6hy";
            var appUserModelId = $"{packageFamilyName}!App";
            var isRunning = IsAppMutexRunning(mutexName);
            var (option, hwnd) = ParseScreensaverArgs(args);
            var startArgs = option switch
            {
                ScreensaverOptions.show => !isRunning ? "screensaver --showExclusive true" : "screensaver --show true",
                ScreensaverOptions.preview => $"screensaver --preview {hwnd}",
                ScreensaverOptions.configure => "screensaver --configure true",
                ScreensaverOptions.undefined => string.Empty,
                _ => string.Empty,
            };

            // 参数不正确，忽略 || 除非处于独占屏幕保护程序模式，否则不要启动新的应用实例。
            if (option == ScreensaverOptions.undefined || (!isRunning && option != ScreensaverOptions.show))
                return;

            // 如果应用已在运行，将通过 ipc 将消息转发给正在运行的实例，否则以独占屏幕保护程序模式启动。
            if (TryGetInnoInstalledAppPath(installerGuid, out string installedPath))
            {
                Process.Start(Path.Combine(installedPath, "Lively.exe"), startArgs);
            }
            else
            {
                // 不适用于 DesktopBridge，Windows 屏幕保护程序不在桌面会话中运行。
                if (!isRunning)
                    return;

                try
                {
                    _ = new ApplicationActivationManager().ActivateApplication(appUserModelId, startArgs, ActivateOptions.None, out _);
                }
                catch { /*忽略*/ }
            }
        }

        // 参考：https://sites.harding.edu/fmccown/screensaver/screensaver.html
        // CC BY-SA 2.0
        private static (ScreensaverOptions, int) ParseScreensaverArgs(string[] args)
        {
            if (args.Length > 0)
            {
                string firstArgument = args[0].ToLower().Trim();
                string secondArgument = null;

                // 处理参数以冒号分隔的情况。
                // 示例：/c:1234567 或 /P:1234567
                // 参考：https://sites.harding.edu/fmccown/screensaver/screensaver.html
                if (firstArgument.Length > 2)
                {
                    secondArgument = firstArgument.Substring(3).Trim();
                    firstArgument = firstArgument.Substring(0, 2);
                }
                else if (args.Length > 1)
                    secondArgument = args[1];

                if (firstArgument == "/c")  // 配置模式
                {
                    return (ScreensaverOptions.configure, 0);
                }
                else if (firstArgument == "/p") // 预览模式
                {
                    return (ScreensaverOptions.preview, int.Parse(secondArgument));
                }
                else if (firstArgument == "/s") // 全屏模式
                {
                    return (ScreensaverOptions.show, 0);
                }
                else
                {
                    // 未定义的参数
                    return (ScreensaverOptions.undefined, 0);
                }
            }
            else  // 无参数 - 与 /c 相同处理
            {
                return (ScreensaverOptions.configure, 0);
            }
        }

        // 路径存储在注册表的 HKLM（管理员安装模式）或 HKCU（非管理员安装模式）中，位于以 AppId 加 _is1 后缀命名的子键下，
        // 该子键位于 SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall 键下（如你所知）。值名称为 Inno Setup: App Path。
        // 该路径还存储在 InstallLocation 中，并额外带有末尾反斜杠，因为 Windows 从那里读取它。但 Inno Setup 读取第一个值。
        // 参考：https://stackoverflow.com/questions/68990713/how-to-access-the-path-of-inno-setup-installed-program-from-outside-of-inno-setu
        private static bool TryGetInnoInstalledAppPath(string appId, out string installPath)
        {
            var appPathValueName = "Inno Setup: App Path";
            var registryPath = $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{appId}}}_is1";

            // 检查 x64 注册表
            installPath = GetRegistryValue(RegistryHive.CurrentUser, registryPath, appPathValueName, RegistryView.Registry64) ??
                GetRegistryValue(RegistryHive.LocalMachine, registryPath, appPathValueName, RegistryView.Registry64);

            // 如果未找到，重试 x86 注册表
            installPath ??= GetRegistryValue(RegistryHive.CurrentUser, registryPath, appPathValueName, RegistryView.Registry32) ??
                    GetRegistryValue(RegistryHive.LocalMachine, registryPath, appPathValueName, RegistryView.Registry32);

            return installPath != null;
        }

        private static bool IsSystemLocked()
        {
            bool result = false;
            var fHandle = GetForegroundWindow();
            try
            {
                GetWindowThreadProcessId(fHandle, out int processID);
                using Process fProcess = Process.GetProcessById(processID);
                result = fProcess.ProcessName.Equals("LockApp", StringComparison.OrdinalIgnoreCase);
            }
            catch { /* 忽略 */ }
            return result;
        }

        private static bool IsAppMutexRunning(string mutexName)
        {
            Mutex mutex = null;
            try
            {
                return Mutex.TryOpenExisting(mutexName, out mutex);
            }
            finally
            {
                mutex?.Dispose();
            }
        }

        private static string GetRegistryValue(RegistryHive hive, string registryPath, string valueName, RegistryView view)
        {
            using var baseKey = RegistryKey.OpenBaseKey(hive, view);
            using var subKey = baseKey.OpenSubKey(registryPath);

            return subKey?.GetValue(valueName) as string;
        }

        private enum ScreensaverOptions
        {
            show,
            preview,
            configure,
            undefined
        }

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);
    }
}
