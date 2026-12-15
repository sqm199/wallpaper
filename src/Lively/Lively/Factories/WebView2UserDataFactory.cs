using Lively.Common;
using Lively.Common.Helpers;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.IO;

namespace Lively.Factories
{
    public class WebView2UserDataFactory : IWebView2UserDataFactory
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        /// <inheritdoc/>
        public string GetUserDataFolder(WallpaperArrangement arrangement, DisplayMonitor display)
        {
            var assemblyName = Path.GetFileNameWithoutExtension(Constants.PlayerPartialPaths.WebView2Path);
            var baseDir = Constants.CommonPaths.TempWebView2Dir;
            // 如果使用相同的参数和相同的 UserData 文件夹，WebView2 会共享进程。
            // 如果 UserData 相同但参数不同，WebView2 初始化会失败。
            // 参考：https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/user-data-folder?tabs=win32
            // 参考：https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/process-model?tabs=csharp
            var subFolder = arrangement switch
            {
                WallpaperArrangement.per => Path.Combine("PerScreen", $"Monitor_{display.Index}"),
                WallpaperArrangement.span => "Span",
                WallpaperArrangement.duplicate => "Duplicate",
                _ => Path.Combine("PerScreen", $"Monitor_{display.Index}"),
            };

            if (PackageUtil.IsRunningAsPackaged)
            {
                try
                {
                    // WebView2 在打包沙盒之外运行，因此如果打包的 LocalCache 存在，我们必须将路径重定向到那里。
                    // 此变通方案解决 Windows 10 22H2 上的一个已知问题：WebView2 不会自动识别重定向后的路径。
                    baseDir = PackageUtil.ValidateAndResolvePath(Constants.CommonPaths.TempWebView2Dir);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);
                }
            }

            return Path.Combine(baseDir, assemblyName, subFolder);
        }

        /// <inheritdoc/>
        public string GetTempUserDataFolder()
        {
            var baseDir = Constants.CommonPaths.CefRootCacheDir;

            if (PackageUtil.IsRunningAsPackaged)
            {
                try
                {
                    baseDir = PackageUtil.ValidateAndResolvePath(Constants.CommonPaths.CefRootCacheDir);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);
                }
            }

            return Path.Combine(baseDir, Path.GetRandomFileName());
        }
    }
}
