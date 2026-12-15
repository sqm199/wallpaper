using Lively.Common.Extensions;
using Lively.Common.Helpers.Files;
using Lively.Common.Helpers.Shell;
using Lively.Common.Helpers.Storage;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

namespace Lively.Common.Factories
{
    public class WallpaperLibraryFactory : IWallpaperLibraryFactory
    {
        public LivelyInfoModel GetMetadata(string folderPath)
        {
            if (!File.Exists(Path.Combine(folderPath, "LivelyInfo.json")))
                throw new FileNotFoundException("LivelyInfo.json not found");

            return JsonStorage<LivelyInfoModel>.LoadData(Path.Combine(folderPath, "LivelyInfo.json")) ?? throw new FileNotFoundException("Corrupted wallpaper metadata");
        }

        public LibraryModel CreateFromDirectory(string folderPath)
        {
            var metadata = GetMetadata(folderPath);
            var result = new LibraryModel
            {
                LivelyInfo = metadata,
                LivelyInfoFolderPath = folderPath,
                LivelyInfoLocalizationPath = Path.Combine(folderPath, "LivelyInfo.loc.json"),
                LivelyPropertyLocalizationPath = Path.Combine(folderPath, "LivelyProperties.loc.json"),
                IsSubscribed = !string.IsNullOrEmpty(metadata.Id),
                Title = metadata.Title,
                Desc = metadata.Desc,
                Author = metadata.Author
            };
            if (metadata.IsAbsolutePath)
            {
                //完整文件路径存储在 Livelyinfo.json 元数据文件中。
                result.FilePath = metadata.FileName;
                //这是为了保持与旧版壁纸文件的向后兼容性。
                //我最初实现此属性时，所有路径都被设为绝对路径，而不仅仅是壁纸路径。
                //但预览 gif 和缩略图始终位于临时的 lively 创建文件夹内。
                result.PreviewClipPath = TryPathCombine(folderPath, Path.GetFileName(metadata.Preview));
                result.ThumbnailPath = TryPathCombine(folderPath, Path.GetFileName(metadata.Thumbnail));

                try
                {
                    result.LivelyPropertyPath = Path.Combine(Directory.GetParent(metadata.FileName).FullName, "LivelyProperties.json");
                }
                catch
                {
                    result.LivelyPropertyPath = null;
                }
            }
            else
            {
                //仅存储相对路径，该路径位于 appdata 文件夹内
                if (metadata.Type.IsOnlineWallpaper())
                    result.FilePath = metadata.FileName;
                else
                {
                    result.FilePath = TryPathCombine(folderPath, metadata.FileName);
                    result.LivelyPropertyPath = TryPathCombine(folderPath, "LivelyProperties.json");
                }
                result.PreviewClipPath = TryPathCombine(folderPath, metadata.Preview);
                result.ThumbnailPath = TryPathCombine(folderPath, metadata.Thumbnail);
            }

            //验证
            result.ThumbnailPath = File.Exists(result.ThumbnailPath) ? result.ThumbnailPath : null;
            result.PreviewClipPath = File.Exists(result.PreviewClipPath) ? result.PreviewClipPath : null;
            //如果可用则使用预览
            result.ImagePath = result.PreviewClipPath ?? result.ThumbnailPath;
            //默认视频播放器属性，否则验证壁纸是否可自定义
            if (metadata.Type.IsMediaWallpaper())
            {
                result.LivelyPropertyPath = File.Exists(result.LivelyPropertyPath) ?
                    result.LivelyPropertyPath : Path.Combine(Constants.CommonPaths.TempVideoDir, "LivelyProperties.json");

                result.LivelyPropertyLocalizationPath = File.Exists(result.LivelyPropertyLocalizationPath) ?
                    result.LivelyPropertyLocalizationPath : Path.Combine(Constants.CommonPaths.TempVideoDir, "LivelyProperties.loc.json");
            }
            else
                result.LivelyPropertyPath = File.Exists(result.LivelyPropertyPath) ? result.LivelyPropertyPath : null;

            return result;
        }

        private static string TryPathCombine(string path1, string path2)
        {
            try
            {
                return Path.Combine(path1, path2);
            }
            catch
            {
                return null;
            }
        }

        public LibraryModel CreateFromMetadata(LivelyInfoModel metadata)
        {
            return new LibraryModel()
            {
                LivelyInfo = metadata,
                Title = metadata.Title,
                Desc = metadata.Desc,
                Author = metadata.Author,
                ImagePath = File.Exists(metadata.Preview) ? metadata.Preview : metadata.Thumbnail,
            };
        }

        public LivelyInfoModel CreateWallpaperPackage(string filePath, string destDirectory, WallpaperType type, string arguments = null)
        {
            if (type.IsDirectoryProject())
            {
                var folderPath = Path.GetDirectoryName(filePath);
                var metadaPath = Path.Combine(folderPath, "LivelyInfo.json");
                if (File.Exists(metadaPath))
                    throw new InvalidOperationException("A LivelyInfo.json file was found in this project folder.\n" +
                        "It looks like this project is already packaged.\n" +
                        "To create a new project, please remove the existing LivelyInfo.json first.");
            }

            var metadata = new LivelyInfoModel()
            {
                Title = type.IsOnlineWallpaper() ? 
                    LinkUtil.GetLastSegmentUrl(filePath) : Path.GetFileNameWithoutExtension(filePath),
                Type = type,
                IsAbsolutePath = true,
                FileName = filePath,
                Contact = type.IsOnlineWallpaper() ? filePath : string.Empty,
                Preview = string.Empty,
                Thumbnail = string.Empty,
                Arguments = arguments,
            };

            Directory.CreateDirectory(destDirectory);
            JsonStorage<LivelyInfoModel>.StoreData(Path.Combine(destDirectory, "LivelyInfo.json"), metadata);
            return metadata;
        }

        public async Task<LivelyInfoModel> CreateMediaWallpaperPackageAsync(string filePath, string destDirectory, bool copyFileToDest)
        {
            var fileType = FileTypes.GetFileType(filePath);
            if (!fileType.IsMediaWallpaper() || fileType.IsOnlineWallpaper())
                return null;

            var title = Path.GetFileNameWithoutExtension(filePath);
            var thumbnailPath = Path.Combine(destDirectory, Path.GetRandomFileName() + ".jpg");
            var metadata = new LivelyInfoModel()
            {
                Title = title,
                Type = fileType,
                IsAbsolutePath = true,
                FileName = filePath,
                Contact = string.Empty,
                Preview = string.Empty,
                Thumbnail = thumbnailPath,
                Arguments = string.Empty,
            };

            Directory.CreateDirectory(destDirectory);
            // 创建缩略图，512x512 的质量取决于文件格式和系统编解码器，不保证一致。
            using var thumbnail = ThumbnailUtil.GetThumbnail(filePath, 512, 512, ThumbnailUtil.ThumbnailOptions.None);
            thumbnail.Save(thumbnailPath, ImageFormat.Jpeg);
            // 更新元数据文件。
            JsonStorage<LivelyInfoModel>.StoreData(Path.Combine(destDirectory, "LivelyInfo.json"), metadata);

            if (copyFileToDest)
                await ConvertAbsoluteToRelativePathAsync(metadata, destDirectory);

            return metadata;
        }

        public async Task ConvertAbsoluteToRelativePathAsync(LivelyInfoModel metadata, string folderPath)
        {
            if (!metadata.IsAbsolutePath)
                return;

            switch (metadata.Type)
            {
                case WallpaperType.video:
                case WallpaperType.gif:
                case WallpaperType.picture:
                    {
                        // 将媒体文件复制到目标位置。
                        var sourcePath = metadata.FileName;
                        var destinationPath = Path.Combine(folderPath, Path.GetFileName(sourcePath));
                        await Task.Run(() => File.Copy(sourcePath, destinationPath, false));
                        // 将完整路径改为相对路径。
                        metadata.FileName = Path.GetFileName(sourcePath);
                    }
                    break;
                case WallpaperType.unityaudio:
                case WallpaperType.app:
                case WallpaperType.web:
                case WallpaperType.webaudio:
                case WallpaperType.bizhawk:
                case WallpaperType.unity:
                case WallpaperType.godot:
                    {
                        // 复制包含该文件的整个目录。
                        var sourceDir = Path.GetDirectoryName(metadata.FileName);
                        await Task.Run(() => FileUtil.DirectoryCopy(sourceDir, folderPath, true));
                        // 将完整路径改为相对路径。
                        metadata.FileName = Path.GetFileName(metadata.FileName);
                    }
                    break;
                case WallpaperType.url:
                case WallpaperType.videostream:
                    {
                        // 无需操作
                    }
                    break;
            }

            // 将完整路径改为相对路径。
            metadata.Thumbnail = File.Exists(metadata.Thumbnail) ? Path.GetFileName(metadata.Thumbnail) : null;
            metadata.Preview = File.Exists(metadata.Preview) ? Path.GetFileName(metadata.Preview) : null;
            metadata.IsAbsolutePath = false;

            // 更新壁纸元数据文件。
            JsonStorage<LivelyInfoModel>.StoreData(Path.Combine(folderPath, "LivelyInfo.json"), metadata);
        }
    }
}