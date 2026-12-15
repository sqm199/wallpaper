using Lively.Common;
using Lively.Common.Extensions;
using Lively.Common.Helpers;
using Lively.Grpc.Client;
using Lively.Models.Enums;
using Lively.UI.Shared.ViewModels;
using Lively.UI.WinUI.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Windows.UI;

namespace Lively.UI.WinUI.Views.Pages
{
    public sealed partial class AppUpdateView : Page
    {
        private readonly AppUpdateViewModel viewModel;

        public AppUpdateView()
        {
            this.InitializeComponent();
            this.viewModel = App.Services.GetRequiredService<AppUpdateViewModel>();
            this.DataContext = this.viewModel;

            InitializeWebView2Async().Await(() => { }, 
                (ex) => viewModel.UpdateChangelogError = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}");
        }

        private async Task InitializeWebView2Async()
        {
            if (!viewModel.IsWebView2Available)
                return;

            var options = new CoreWebView2EnvironmentOptions();
            // WebView2 在打包沙盒之外运行，因此如果打包后的 LocalCache 存在，我们必须将路径重定向到那里。
            // 此变通方法解决了 Windows 10 22H2 上的一个已知问题：WebView2 不会自动采用重定向后的路径。
            var resolvedTempWebView2Dir = PackageUtil.ValidateAndResolvePath(Constants.CommonPaths.TempWebView2Dir);
            var userDataDir = Path.Combine(resolvedTempWebView2Dir, Assembly.GetExecutingAssembly().GetName().Name);
            var webView2Environment = await CoreWebView2Environment.CreateWithOptionsAsync(null, userDataDir, options);
            await WebView.EnsureCoreWebView2Async(webView2Environment);
        }

        // 参考：https://github.com/MicrosoftEdge/WebView2Samples
        private void WebView_CoreWebView2Initialized(WebView2 sender, CoreWebView2InitializedEventArgs args)
        {
            if (args.Exception != null)
            {
                viewModel.UpdateChangelogError = $"Exception: {args.Exception.GetType().Name}\nMessage: {args.Exception.Message}";
            }
            else
            {
                // 设置网站以匹配应用界面
                var pageTheme = App.Services.GetRequiredService<IUserSettingsClient>().Settings.ApplicationTheme switch
                {
                    AppTheme.Auto => "auto", // 网站根据 WebView 的变化处理主题切换。
                    AppTheme.Light => "light",
                    AppTheme.Dark => "dark",
                    _ => "auto",
                };
                var accentColorDark1 = ((Color)App.Current.Resources["SystemAccentColorDark1"]).ToHex().Substring(1);
                var accentColorLight1 = ((Color)App.Current.Resources["SystemAccentColorLight1"]).ToHex().Substring(1);
                var param = $"?source=app&theme={pageTheme}&colorLight={accentColorLight1}&colorDark={accentColorDark1}";

                var url = viewModel.IsBetaBuild ?
                    $"https://www.livelywallpaper.net/changelog/beta.html{param}" :
                    $"https://www.livelywallpaper.net/changelog/{param}";
                WebView.Source = LinkUtil.SanitizeUrl(url);

                WebView.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
                // 主题需要设置 css，参考：https://github.com/MicrosoftEdge/WebView2Feedback/issues/4426
                WebView.CoreWebView2.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Auto;
                // 禁止上下文菜单和开发者工具
                WebView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
                WebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            }
        }

        private void CoreWebView2_NewWindowRequested(Microsoft.Web.WebView2.Core.CoreWebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2NewWindowRequestedEventArgs args)
        {
            // 阻止弹窗
            if (!args.IsUserInitiated)
                return;

            // 在默认浏览器中打开超链接
            args.Handled = true;
            LinkUtil.OpenBrowser(args.Uri);
        }

        private void WebView_NavigationStarting(WebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs args)
        {

            // 停留在页面内
            // livelywallpaper.net 是一个重定向，暂时允许。
            //if (args.IsRedirected)
            //{
            //    args.Cancel = true;
            //    return;
            //}

            WebViewProgress.Visibility = Visibility.Visible;
        }

        private void WebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
        {
            // 重置为默认值
            WebView.DefaultBackgroundColor = Colors.White;
            WebViewProgress.Visibility = Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BackgroundGridShadow.Receivers.Add(BackgroundGrid);
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            WebView.Close();
        }
    }
}
