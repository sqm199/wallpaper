using Lively.Gallery.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// 若要详细了解 WinUI、WinUI 项目结构，
// 以及项目模板的更多信息，请参见：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.Pages.Gallery
{
    /// <summary>
    /// 一个可独立使用或在 Frame 中导航到的空白页面。
    /// </summary>
    public sealed partial class GalleryView : Page
    {
        private bool isAuthenticated = false;
        private readonly List<(Type Page, string tag)> pages = new List<(Type Page, string tag)>
        {
            (typeof(GalleryLoginView), "login"),
            (typeof(GalleryLibraryView), "library"),
            (typeof(GalleryFeaturedView), "featured"),
            (typeof(GallerySubscriptionView), "subscription"),
            (typeof(ManageAccountView), "profile"),
        };

        public GalleryView()
        {
            this.InitializeComponent();
            var gallery = App.Services.GetRequiredService<GalleryClient>();
            if (gallery.IsLoggedIn)
            {
                NavigatePage("library");
                isAuthenticated = true;
            }
            else
            {
                NavigatePage("login");
                //navView.IsPaneVisible = false;
                navView.Margin = new Thickness(-50, 0, 0, 0);
                gallery.LoggedIn += (_, _) =>
                {
                    isAuthenticated = true;
                    this.DispatcherQueue.TryEnqueue(async () =>
                    {
                        await Task.Delay(2000);
                        NavigatePage("library");
                        navView.Margin = new Thickness(0);
                        //navView.IsPaneVisible = true 会引发 ArgumentException
                        //navView.IsPaneVisible = true;
                    });
                };
            }
        }

        private void navView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer != null && isAuthenticated)
            {
                var navItemTag = args.InvokedItemContainer.Tag.ToString();
                NavigatePage(navItemTag);
            }
        }

        private void NavigatePage(string tag, object arg = null)
        {
            var nextNavPageType = pages.FirstOrDefault(p => p.tag.Equals(tag)).Page;
            // 在导航前获取页面类型，以便防止后退堆栈中出现重复项。
            var preNavPageType = contentFrame.CurrentSourcePageType;
            // 仅当所选页面当前未加载时才进行导航。
            if (!(nextNavPageType is null) && !Type.Equals(preNavPageType, nextNavPageType))
            {
                contentFrame.Navigate(nextNavPageType, arg, new DrillInNavigationTransitionInfo());

                var item = navView.MenuItems.FirstOrDefault(x => ((NavigationViewItem)x).Tag.ToString() == tag) ?? 
                    navView.FooterMenuItems.FirstOrDefault(x => ((NavigationViewItem)x).Tag.ToString() == tag);
                //仅在可见时显示选择。
                navView.SelectedItem = ((UIElement)item).Visibility != Visibility.Collapsed ? item : navView.SelectedItem;
            }
        }
    }
}
