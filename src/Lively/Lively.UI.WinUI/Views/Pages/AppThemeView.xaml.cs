using Lively.Common;
using Lively.UI.Shared.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

// 如需详细了解 WinUI、WinUI 项目结构以及项目模板，
// 请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.Pages
{
    /// <summary>
    /// 一个空页面，可单独使用，也可导航到 Frame 中。
    /// </summary>
    public sealed partial class AppThemeView : Page
    {
        public AppThemeView()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetRequiredService<AppThemeViewModel>();
        }

        //NavigateUri 不起作用，问题：https://github.com/microsoft/microsoft-ui-xaml/issues/5630
        private void Color_HyperlinkButton_Click(object sender, RoutedEventArgs e) => LinkUtil.OpenBrowser("ms-settings:colors");
    }
}
