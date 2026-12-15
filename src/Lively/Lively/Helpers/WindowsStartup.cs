using Lively.Common.Helpers;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace Lively.Helpers
{
    public static class WindowsStartup
    {
        public async static Task<StartupTaskState> TrySetStartup(bool isStartWithWindow)
        {
            var result = StartupTaskState.Disabled;
            try
            {
                if (PackageUtil.IsRunningAsPackaged)
                    result = await SetStartupTask(isStartWithWindow);
                else
                    SetStartupRegistry(isStartWithWindow);
            }
            catch
            {
                return result;
            }
            return result;
        }

        /// <summary>
        /// 在当前用户（仅限当前用户）的注册表中以应用名称 "livelywpf" 添加开机启动项。（不需要管理员权限）。
        /// </summary>
        /// <param name="isStartWithWindows">添加或删除启动项。</param>
        private static void SetStartupRegistry(bool isStartWithWindows = false)
        {
            Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            Assembly curAssembly = Assembly.GetExecutingAssembly();
            try
            {
                if (isStartWithWindows)
                {
                    key.SetValue(curAssembly.GetName().Name, "\"" + Path.ChangeExtension(curAssembly.Location, ".exe") + "\"");
                }
                else
                {
                    key.DeleteValue(curAssembly.GetName().Name, false);
                }
            }
            finally
            {
                key.Close();
            }
        }

        //ref: https://docs.microsoft.com/en-us/uwp/api/windows.applicationmodel.startuptask?view=winrt-19041
        private async static Task<StartupTaskState> SetStartupTask(bool isStartWithWindows = false)
        {
            // 传入你在 appxmanifest 文件中指定的任务 ID
            StartupTask startupTask = await StartupTask.GetAsync("AppStartup");
            var startupState = startupTask.State;
            switch (startupState)
            {
                case StartupTaskState.Disabled:
                    {
                        // 任务已禁用，但可以启用。
                        // 调用 RequestEnableAsync() 时请确保位于 UI 线程
                        if (isStartWithWindows)
                            startupState = await startupTask.RequestEnableAsync();
                    }
                    break;
                case StartupTaskState.DisabledByUser:
                    {
                        // 任务已被禁用，用户必须手动启用。
                    }
                    break;
                case StartupTaskState.DisabledByPolicy:
                    {
                        // 启动项已被组策略禁用，或此设备不支持。
                    }
                    break;
                case StartupTaskState.Enabled:
                    {
                        if (!isStartWithWindows)
                            startupTask.Disable();
                    }
                    break;
                    default:
                    {
                        if (isStartWithWindows)
                            startupState = await startupTask.RequestEnableAsync();
                    }
                    break;
            }
            return startupState;
        }
    }
}
