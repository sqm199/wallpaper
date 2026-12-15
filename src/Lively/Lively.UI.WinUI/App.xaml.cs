using CommandLine;
using Lively.Common.Factories;
using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.Services;
using Lively.Gallery.Client;
using Lively.Grpc.Client;
using Lively.ML.DepthEstimate;
using Lively.Models.Enums;
using Lively.UI.Shared.Factories;
using Lively.UI.Shared.ViewModels;
using Lively.UI.WinUI.Services;
using Lively.UI.WinUI.Views.LivelyProperty;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using WinUIEx;
using static Lively.Common.Constants;

// 若要详细了解 WinUI、WinUI 项目结构
// 以及我们的项目模板，请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI
{
    /// <summary>
    /// 提供应用程序特定的行为以补充默认的 Application 类。
    /// </summary>
    public partial class App : Application
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly IServiceProvider _serviceProvider;
        /// <summary>
        /// 获取当前应用程序实例的 <see cref="IServiceProvider"/> 实例。
        /// </summary>
        public static IServiceProvider Services
        {
            get
            {
                IServiceProvider serviceProvider = ((App)Current)._serviceProvider;
                return serviceProvider ?? throw new InvalidOperationException("The service provider is not initialized");
            }
        }

        public static StartArgs StartFlags { get; private set; } = new();

        /// <summary>
        /// 初始化单例应用程序对象。这是执行的第一行用户代码，
        /// 因此逻辑上等价于 main() 或 WinMain()。
        /// </summary>
        public App()
        {
            if (!AppLifeCycleUtil.IsAppMutexRunning(SingleInstance.UniqueAppName))
            {
                _ = NativeMethods.MessageBox(IntPtr.Zero, "Wallpaper core is not running, run Lively.exe first before opening UI.", "Lively Wallpaper", 16);
                //Sad dev noises.. this.Exit() does not work without Window: https://github.com/microsoft/microsoft-ui-xaml/issues/5931
                Process.GetCurrentProcess().Kill();
            }

            this.InitializeComponent();
            _serviceProvider = ConfigureServices();
            var userSettings = Services.GetRequiredService<IUserSettingsClient>();
            SetAppTheme(userSettings.Settings.ApplicationTheme);
            //Services.GetRequiredService<SettingsViewModel>().AppThemeChanged += (s, e) => SetAppTheme(e);

            SetupUnhandledExceptionLogging();
        }

        /// <summary>
        /// 当最终用户正常启动应用程序时调用。当应用程序为打开特定文件而启动时，
        /// 将使用其他入口点。
        /// </summary>
        /// <param name="args">启动请求和进程的详细信息。</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            //变通方案，LaunchActivatedEventArgs 不工作：https://github.com/microsoft/microsoft-ui-xaml/issues/3368   
            var cmdArgs = Environment.GetCommandLineArgs().Skip(1).ToArray();
            if (cmdArgs.Any())
            {
                Parser.Default.ParseArguments<StartArgs>(cmdArgs)
                    .WithParsed((x) => StartFlags = x)
                    .WithNotParsed((x) => Logger.Error(x));
                if (StartFlags.TrayWidget)
                {
                    var desktopCore = Services.GetRequiredService<IDesktopCoreClient>();
                    var items = desktopCore.Wallpapers.Where(x => x.LivelyPropertyCopyPath != null);
                    if (items.Any())
                    {
                        var selection = items.FirstOrDefault(x => x.Display.IsPrimary) ?? items.First();
                        if (selection is not null)
                        {
                            var libraryVm = Services.GetRequiredService<LibraryViewModel>();
                            var model = libraryVm.LibraryItems.FirstOrDefault(x => selection.LivelyInfoFolderPath == x.LivelyInfoFolderPath);
                            var viewModel = App.Services.GetRequiredService<CustomiseWallpaperViewModel>();
                            if (model is not null)
                            {
                                var window = new LivelyPropertiesTray(viewModel);
                                window.Title = model.Title;
                                window.Closed += (s, e) =>
                                {
                                    viewModel.OnClose();
                                    App.ShutDown();
                                };
                                viewModel.Load(model);
                                window.Show();
                            }
                        }
                    }
                }
                else if (StartFlags.AppUpdate)
                {
                    var m_window = Services.GetRequiredService<MainWindow>();
                    m_window.Activate();
                    Services.GetRequiredService<IMainNavigator>().NavigateTo(ContentPageType.appupdate);
                }
                else
                {
                    //TODO
                }
            }
            else
            {
                var m_window = Services.GetRequiredService<MainWindow>();
                m_window.Activate();
            }
        }

        private IServiceProvider ConfigureServices()
        {
            var provider = new ServiceCollection()
                // 单例
                .AddSingleton<IDesktopCoreClient, WinDesktopCoreClient>()
                .AddSingleton<IUserSettingsClient, UserSettingsClient>()
                .AddSingleton<IDisplayManagerClient, DisplayManagerClient>()
                .AddSingleton<ICommandsClient, CommandsClient>()
                .AddSingleton<IAppUpdaterClient, AppUpdaterClient>()
                .AddSingleton<IDialogService, DialogService>()
                .AddSingleton<IDispatcherService, DispatcherService>()
                .AddSingleton<IResourceService, ResourceService>()
                .AddSingleton<IMainNavigator, MainNavigator>()
                .AddSingleton<MainWindow>()
                .AddSingleton<MainViewModel>()
                .AddSingleton<GalleryClient>((e) => new GalleryClient(e.GetRequiredService<IHttpClientFactory>(), "http://api.livelywallpaper.net/api/",
                    "https://accounts.google.com/o/oauth2/auth/oauthchooseaccount?client_id=923081992071-qg27j4uhasb3r4lasb9cb19nbhvgbb34.apps.googleusercontent.com&redirect_uri=http://127.0.0.1:43821/signin-oidc&scope=email%20openid%20profile&response_type=code&state=asdafwswdwefwsdg&flowName=GeneralOAuthFlow",
                    "https://github.com/login/oauth/authorize?client_id=bbfd46fbb54895ecee74&redirect_uri=http://127.0.0.1:43821/signin-oidc-github&scope=user:email",
                    new JsonTokenStore()))
                .AddSingleton<LibraryViewModel>() //存储和跟踪库项目。
                .AddSingleton<GalleryViewModel>()
                .AddSingleton<GallerySubscriptionViewModel>()
                .AddSingleton<AppUpdateViewModel>()
                .AddSingleton<ICacheService, DiskCacheService>((e) => new DiskCacheService(e.GetRequiredService<IHttpClientFactory>(), Path.Combine(Path.GetTempPath(), "Lively Wallpaper", "gallery")))
                .AddSingleton<IDepthEstimate, MiDaS>()
                // 作用域
                .AddScoped<IDialogNavigator, DialogNavigator>()
                // 瞬态
                .AddTransient<AboutViewModel>()
                .AddTransient<CustomiseWallpaperViewModel>()
                .AddTransient<AddWallpaperViewModel>()
                .AddTransient<ControlPanelViewModel>()
                .AddTransient<ScreensaverLayoutViewModel>()
                .AddTransient<WallpaperLayoutViewModel>()
                .AddTransient<ChooseDisplayViewModel>()
                .AddTransient<FindMoreAppsViewModel>()
                .AddTransient<AppThemeViewModel>()
                .AddTransient<GalleryLoginViewModel>()
                .AddTransient<ManageAccountViewModel>()
                .AddTransient<RestoreWallpaperViewModel>()
                .AddTransient<AddWallpaperCreateViewModel>()
                .AddTransient<DepthEstimateWallpaperViewModel>()
                .AddTransient<SettingsGeneralViewModel>()
                .AddTransient<SettingsPerformanceViewModel>()
                .AddTransient<SettingsWallpaperViewModel>()
                .AddTransient<SettingsScreensaverViewModel>()
                .AddTransient<SettingsSystemViewModel>()
                .AddTransient<ShareWallpaperViewModel>()
                .AddTransient<AddWallpaperDataViewModel>()
                .AddTransient<IFileService, FileService>()
                .AddTransient<IApplicationsFactory, ApplicationsFactory>()
                .AddTransient<IApplicationsRulesFactory, ApplicationsRulesFactory>()
                .AddTransient<IWallpaperLibraryFactory, WallpaperLibraryFactory>()
                .AddTransient<IAppThemeFactory, AppThemeFactory>()
                .AddTransient<IDownloadService, HttpDownloadService>()
                .AddTransient<IMediaFormatConverter, MediaFormatConverter>()
                .AddTransient<IAudioDeviceFactory, AudioDeviceFactory>()
                //https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests
                .AddHttpClient()
                .BuildServiceProvider();

            return provider;
        }

        //无法在运行时更改。
        //问题：https://github.com/microsoft/microsoft-ui-xaml/issues/4474
        private void SetAppTheme(Models.Enums.AppTheme theme)
        {
            switch (theme)
            {
                case Models.Enums.AppTheme.Auto:
                    //无操作
                    break;
                case Models.Enums.AppTheme.Light:
                    this.RequestedTheme = ApplicationTheme.Light;
                    break;
                case Models.Enums.AppTheme.Dark:
                    this.RequestedTheme = ApplicationTheme.Dark;
                    break;
            }
        }

        //不起作用，唉..
        //问题：https://github.com/microsoft/microsoft-ui-xaml/issues/5221
        private void SetupUnhandledExceptionLogging()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                LogUnhandledException((Exception)e.ExceptionObject);

            TaskScheduler.UnobservedTaskException += (s, e) =>
                LogUnhandledException(e.Exception);

            this.UnhandledException += (s, e) =>
                LogUnhandledException(e.Exception);

            Windows.ApplicationModel.Core.CoreApplication.UnhandledErrorDetected += (s, e) =>
                LogUnhandledException(e.UnhandledError);
        }

        private void LogUnhandledException<T>(T exception) => Logger.Error(exception);

        public static void ShutDown()
        {
            try
            {
                ((ServiceProvider)App.Services)?.Dispose();
            }
            catch (InvalidOperationException) { /* 未初始化 */ }

            //Stackoverflow 异常 :L
            //注意：没有 Window 时 Exit() 不起作用：https://github.com/microsoft/microsoft-ui-xaml/issues/5931
            //((App)Current).Exit();
        }
    }
}
