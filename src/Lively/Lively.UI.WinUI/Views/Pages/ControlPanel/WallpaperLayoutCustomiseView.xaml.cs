using Lively.Models;
using Lively.UI.WinUI.Views.LivelyProperty;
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
using Windows.Foundation;
using Windows.Foundation.Collections;

// 要了解有关 WinUI、WinUI 项目结构和
// 项目模板的更多信息，请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.Pages.ControlPanel
{
    /// <summary>
    /// 一个可独立使用，或可在 Frame 内导航到的空白页面。
    /// </summary>
    public sealed partial class WallpaperLayoutCustomiseView : Page
    {
        public WallpaperLayoutCustomiseView()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e) =>
            contentFrame.Navigate(typeof(LivelyPropertiesView), e.Parameter);
    }
}
