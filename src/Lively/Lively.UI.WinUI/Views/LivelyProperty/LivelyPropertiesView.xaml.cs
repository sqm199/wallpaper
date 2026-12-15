using Lively.UI.Shared.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Lively.UI.WinUI.Views.LivelyProperty
{
    public sealed partial class LivelyPropertiesView : Page
    {
        private CustomiseWallpaperViewModel viewModel;

        // Frame 的默认构造函数。
        public LivelyPropertiesView()
        {
            this.InitializeComponent();
        }

        // 对话框构造函数。
        public LivelyPropertiesView(CustomiseWallpaperViewModel viewModel) : this()
        {
            this.viewModel = viewModel;
            this.DataContext = this.viewModel;
        }

        // Frame 构造函数。
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.viewModel = e.Parameter as CustomiseWallpaperViewModel;
            this.DataContext = this.viewModel;
        }

        //protected override void OnNavigatedFrom(NavigationEventArgs e)
        //{
        //    viewModel.OnClose();
        //}
    }
}
