using Lively.UI.Shared.ViewModels;
using Microsoft.UI.Xaml.Controls;

// 要了解有关 WinUI、WinUI 项目结构和
// 项目模板的更多信息，请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.Pages
{
    /// <summary>
    /// 一个可独立使用，或可在 Frame 内导航到的空白页面。
    /// </summary>
    public sealed partial class DepthEstimateWallpaperView : Page
    {
        public DepthEstimateWallpaperView(DepthEstimateWallpaperViewModel vm)
        {
            this.InitializeComponent();
            this.DataContext = vm;

            this.Loaded += (_, _) =>
            {
                BackgroundGridShadow.Receivers.Add(BackgroundGrid);
            };
        }
    }
}
