using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lively.Common.Extensions;
using Lively.Common.Factories;
using Lively.Common.Helpers.Storage;
using Lively.Common.Services;
using Lively.Core;
using Lively.Helpers;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace Lively.ViewModels
{
    public partial class LibraryPreviewViewModel : ObservableObject
    {
        public event EventHandler<bool> OnWindowCloseRequested;
        private readonly IUserSettingsService userSettings;
        private readonly IWallpaperLibraryFactory wallpaperLibraryFactory;

        // 动画预览参数，参考：1. 30c,120s 2. 15c, 90s
        private readonly int previewAnimationDelay = 1000 * 1 / 30; //单位为毫秒 (1/fps)
        private readonly int previewSaveAnimationDelay = 1000 * 1 / 120;
        private readonly int previewTotalFrames = 60;

        public LibraryPreviewViewModel(IUserSettingsService userSettings, IWallpaperLibraryFactory wallpaperLibraryFactory)
        {
            this.userSettings = userSettings;
            this.wallpaperLibraryFactory = wallpaperLibraryFactory;
        }

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string author;

        [ObservableProperty]
        private string url;

        [ObservableProperty]
        private bool isUserEditable = true;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
        private bool isProcessing = false;

        [ObservableProperty]
        private double currentProgress;

        public IWallpaper Wallpaper { get; set; }

        public Size CaptureArea { get; set; }

        public Rect CapturePosition { get; set; }

        [RelayCommand]
        private async Task Start()
        {
            try
            {
                IsProcessing = true;
                var fileType = Wallpaper.Model.LivelyInfo.Type;
                var destPath = Wallpaper.Model.LivelyInfoFolderPath;
                var thumbnailPath = Path.Combine(destPath, Path.GetRandomFileName() + ".jpg");
                var previewPath = Path.Combine(destPath, Path.GetRandomFileName() + ".gif");
                // 将更改最终写入磁盘。
                UpdateWallpaperFiles(Wallpaper.Model,
                    Title,
                    Author,
                    Description,
                    Url,
                    thumbnailPath,
                    previewPath);

                // 开始在内存中捕获壁纸预览。
                var createPreviewTask = CreateThumbnailAndPreview(CaptureArea,
                    CapturePosition,
                    thumbnailPath,
                    previewPath,
                    previewAnimationDelay,
                    previewSaveAnimationDelay,
                    previewTotalFrames,
                    userSettings.Settings.GifCapture && Wallpaper.Category != WallpaperType.picture,
                    new Progress<int>(percent => CurrentProgress = percent - 1));

                // 将文件复制到目标位置，即绝对路径 -> 相对路径。
                // 如果正在编辑现有壁纸，也会进行转换。
                // 重要：请确保用户已确认项目目录后再执行此步骤，
                // 尤其要避免转换 "C:\index.html" 之类的关键系统/根路径。
                var absoluteToRelativePathConvertionTask =
                    wallpaperLibraryFactory.ConvertAbsoluteToRelativePathAsync(Wallpaper.Model.LivelyInfo, destPath);

                await Task.WhenAll(createPreviewTask, absoluteToRelativePathConvertionTask);
            }
            finally 
            {
                IsProcessing = false;
            }
            OnWindowCloseRequested?.Invoke(this, true);
        }

        [RelayCommand(CanExecute = nameof(CanCancel))]
        private void Cancel()
        {
            OnWindowCloseRequested?.Invoke(this, false);
        }

        private bool CanCancel() => !IsProcessing;

        public void LoadModel(LivelyInfoModel model)
        {
            Title = model.Title;
            Author = model.Author;
            Description = model.Desc;
            Url = model.Contact;
        }

        private static async Task CreateThumbnailAndPreview(Size area,
            Rect pos,
            string thumbnailFilePath,
            string previewFilePath,
            int previewAnimationDelay,
            int previewSaveAnimationDelay,
            int previewTotalFrames,
            bool isCreatePreview,
            IProgress<int>? progress)
        {
            // 缩略图
            CaptureScreen.CopyScreen(
               thumbnailFilePath,
               (int)pos.Left,
               (int)pos.Top,
               (int)area.Width,
               (int)area.Height);

            // 动画预览
            if (isCreatePreview)
            {
                // 捕获期间窗口位置已锁定，无需更新捕获位置。
                await CaptureScreen.CaptureGif(
                       previewFilePath,
                       (int)pos.Left,
                       (int)pos.Top,
                       (int)pos.Width,
                       (int)pos.Height,
                       previewAnimationDelay,
                       previewSaveAnimationDelay,
                       previewTotalFrames,
                       progress);
            }
        }

        private static void UpdateWallpaperFiles(
            LibraryModel model,
            string title,
            string author,
            string description,
            string url,
            string thumbnailPath,
            string previewPath)
        {
            try
            {
                // 如果存在先前的缩略图/预览，则将其删除。
                if (File.Exists(model.ThumbnailPath))
                    File.Delete(model.ThumbnailPath);
                if (File.Exists(model.PreviewClipPath))
                    File.Delete(model.PreviewClipPath);
            }
            catch { /* 无需操作 */ }

            // 更新元数据。
            model.LivelyInfo.Title = title;
            model.LivelyInfo.Author = author;
            model.LivelyInfo.Desc = description;
            model.LivelyInfo.Contact = url;
            model.LivelyInfo.Thumbnail = model.LivelyInfo.IsAbsolutePath ? thumbnailPath : Path.GetFileName(thumbnailPath);
            model.LivelyInfo.Preview = model.LivelyInfo.IsAbsolutePath ? previewPath : Path.GetFileName(previewPath);
            // 更新元数据文件。
            JsonStorage<LivelyInfoModel>.StoreData(Path.Combine(model.LivelyInfoFolderPath, "LivelyInfo.json"), model.LivelyInfo);
        }
    }
}
