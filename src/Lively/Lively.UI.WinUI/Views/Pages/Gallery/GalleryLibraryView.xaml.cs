using CommunityToolkit.WinUI;
using Lively.UI.Shared.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

// 若要详细了解 WinUI、WinUI 项目结构，
// 以及我们的项目模板，请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.Pages.Gallery
{
    /// <summary>
    /// 一个可在单独使用或在 Frame 内导航的空页面。
    /// </summary>
    public sealed partial class GalleryLibraryView : Page
    {
        public GalleryLibraryView()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetRequiredService<GalleryViewModel>();
            this.Loaded += (_, _) =>
            {
                var scrollViewer = gridView.FindDescendant<ScrollViewer>();
                scrollViewer.ViewChanged += ScrollViewer_ViewChanged;
            };
        }

        private void ScrollViewer_ViewChanged(object sender, ScrollViewerViewChangedEventArgs e)
        {
            var sv = sender as ScrollViewer;
            var verticalOffset = sv.VerticalOffset;
            var maxVerticalOffset = sv.ScrollableHeight;

            if (maxVerticalOffset < 0 ||
                verticalOffset == maxVerticalOffset)
            {
                // 已滚动到底部
                MoreMessage.Visibility = Visibility.Visible;
            }
            /*
            else if (maxVerticalOffset < 0 ||
                verticalOffset == 0)
            {
                // Scrolled to top
            }
            */
            else
            {
                // 其他
                MoreMessage.Visibility = Visibility.Collapsed;
            }
        }
    }
}
