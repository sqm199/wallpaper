using ICSharpCode.SharpZipLib.Zip;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.IO;
using System.Linq;

namespace Lively.Common
{
    public static class FileTypes
    {
        public static readonly FileTypeModel[] SupportedFormats = [
            new (WallpaperType.video, [".wmv", ".avi", ".flv", ".m4v",
                    ".mkv", ".mov", ".mp4", ".mp4v", ".mpeg4",
                    ".mpg", ".webm", ".ogm", ".ogv", ".ogx" ]),
            new (WallpaperType.picture, [".jpg", ".jpeg", ".png",
                    ".bmp", ".tif", ".tiff", ".webp", ".jfif" ]),
            new (WallpaperType.gif, [".gif"]),
            //new FileData(WallpaperType.heic, new string[] {".heic" }),//, ".heics", ".heif", ".heifs" }),
            new (WallpaperType.web, [".html"]),
            new (WallpaperType.webaudio, [".html"]),
            new (WallpaperType.app, [".exe"]),
            //new FileFilter(WallpaperType.unity,"*.exe"),
            //new FileFilter(WallpaperType.unityaudio,"Unity Audio Visualiser |*.exe"),
            new (WallpaperType.godot, [".exe"])
        ];

        /// <summary>
        /// 根据文件信息识别 Lively 壁纸类型。
        /// <br>如果有多个壁纸类型具有相同的扩展名，则选择第一个匹配的结果。</br>
        /// </summary>
        /// <param name="filePath">文件路径。</param>
        /// <returns>不支持时返回 -1，Lively .zip 返回 100</returns>
        public static WallpaperType GetFileType(string filePath)
        {
            // 注意：将来是否改用文件头而非扩展名来验证文件类型？
            var item = SupportedFormats.FirstOrDefault(
                x => x.Extentions.Any(y => y.Equals(Path.GetExtension(filePath), StringComparison.OrdinalIgnoreCase)));

            return item != null ? item.Type : (WallpaperType)(-1);
        }

        /// <summary>
        /// 验证归档是否为 Lively 壁纸包。
        /// </summary>
        public static bool IsWallpaperPackage(string archivePath)
        {
            try
            {
                using Stream fsInput = File.OpenRead(archivePath);
                using var zf = new ZipFile(fsInput);

                return zf.FindEntry("LivelyInfo.json", true) != -1;
            }
            catch {
                return false;
            }
        }

        public static bool IsWallpaperPackageExtension(string filePath) 
            => Path.GetExtension(filePath).Equals(".zip", StringComparison.OrdinalIgnoreCase);
    }
}
