using Lively.Common.Helpers.Pinvoke;
using Lively.Models;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;

namespace Lively.Common.Factories
{
    public class ApplicationsFactory : IApplicationsFactory
    {
        private readonly string cacheDir = Path.Combine(Constants.CommonPaths.TempDir, "icons");

        public ApplicationModel CreateApp(IntPtr hwnd)
        {
            try
            {
                NativeMethods.GetWindowThreadProcessId(hwnd, out int pid);
                var process = Process.GetProcessById(pid);
                return CreateApp(process);
            }
            catch
            {
                return null;
            }
        }

        public ApplicationModel CreateApp(Process process)
        {
            var model = new ApplicationModel();
            try
            {
                //可能抛出异常
                model.AppName = process.ProcessName;
                //变通方案：x86 应用无法访问 x64 应用的 Process.MainModule
                int capacity = 1024;
                var sb = new StringBuilder(capacity);
                if (!NativeMethods.QueryFullProcessImageName(process.Handle, 0, sb, ref capacity))
                    throw new Win32Exception();

                model.AppPath = sb.ToString(0, capacity);
            }
            catch
            {
                //获取进程信息失败。
                return null;
            }

            try
            {
                Directory.CreateDirectory(cacheDir);
                var iconPath = Path.Combine(cacheDir, model.AppName);
                if (!File.Exists(iconPath))
                {
                    //临时缓存
                    Icon.ExtractAssociatedIcon(model.AppPath).ToBitmap().Save(iconPath);
                }
                model.AppIcon = iconPath;
            }
            catch { /* 即使没有图标，模型仍有使用价值 */ }

            return model;
        }

        public ApplicationModel CreateApp(string path)
        {
            var model = new ApplicationModel
            {
                AppName = Path.GetFileNameWithoutExtension(path),
                AppPath = path
            };

            try
            {
                Directory.CreateDirectory(cacheDir);
                var iconPath = Path.Combine(cacheDir, model.AppName);
                if (!File.Exists(iconPath))
                {
                    Icon.ExtractAssociatedIcon(model.AppPath).ToBitmap().Save(iconPath);
                }
                model.AppIcon = iconPath;
            }
            catch { /* 即使没有图标，模型仍有使用价值 */ }

            return model;
        }
    }
}
