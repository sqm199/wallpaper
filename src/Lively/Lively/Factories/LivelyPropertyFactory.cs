using Lively.Common;
using Lively.Common.Services;
using Lively.Models;
using Lively.Models.Enums;
using System.IO;

namespace Lively.Factories
{
    public class LivelyPropertyFactory : ILivelyPropertyFactory
    {
        public string CreateLivelyPropertyFolder(LibraryModel model, DisplayMonitor display, WallpaperArrangement arrangement, IUserSettingsService userSettings)
        {
            // 不支持自定义。
            if (model.LivelyPropertyPath is null)
                return null;

            string propertyCopyPath = null;
            var dataFolder = Path.Combine(userSettings.Settings.WallpaperDir, Constants.CommonPartialPaths.WallpaperSettingsDir);
            try
            {
                // 在 SaveData/wpdata/ 下用壁纸文件夹名创建目录，并将 livelyproperties.json 复制到其中。
                // 后续修改针对该副本文件进行。
                string wallpaperDataDirectoryPath = null;
                switch (arrangement)
                {
                    case WallpaperArrangement.per:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.LivelyInfoFolderPath).Name, display.Index.ToString());
                        break;
                    case WallpaperArrangement.span:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.LivelyInfoFolderPath).Name, "span");
                        break;
                    case WallpaperArrangement.duplicate:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(model.LivelyInfoFolderPath).Name, "duplicate");
                        break;
                }
                Directory.CreateDirectory(wallpaperDataDirectoryPath);
                // 如果未找到副本，则复制原始文件..
                propertyCopyPath = Path.Combine(wallpaperDataDirectoryPath, "LivelyProperties.json");
                if (!File.Exists(propertyCopyPath))
                    File.Copy(model.LivelyPropertyPath, propertyCopyPath);
            }
            catch { /* 忽略，属于文件相关问题，视为壁纸不可自定义。 */ }

            return propertyCopyPath;
        }
    }
}
