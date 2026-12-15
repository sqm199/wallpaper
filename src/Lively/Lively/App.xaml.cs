using CommandLine;
using GrpcDotNetNamedPipes;
using Lively.Commandline;
using Lively.Common;
using Lively.Common.Factories;
using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.Services;
using Lively.Core;
using Lively.Core.Display;
using Lively.Core.Suspend;
using Lively.Core.Watchdog;
using Lively.Factories;
using Lively.Grpc.Common.Proto.Commands;
using Lively.Grpc.Common.Proto.Desktop;
using Lively.Grpc.Common.Proto.Display;
using Lively.Grpc.Common.Proto.Update;
using Lively.Helpers;
using Lively.Models.Enums;
using Lively.Models.Services;
using Lively.RPC;
using Lively.Services;
using Lively.ViewModels;
using Lively.Views.WindowMsg;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using static Lively.Common.CommandlineArgs;

namespace Lively
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly NamedPipeServer grpcServer;
        private int updateNotifyAmt = 1;
        private static Mutex mutex;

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
        public static bool IsExclusiveScreensaverMode { get; private set; }

        public App()
        {
            // 命令行参数，第一个元素是应用程序路径。
            var commandArgs = Environment.GetCommandLineArgs().Skip(1).ToArray();
            try
            {
                if (!AcquireMutex())
                {
                    try
                    {
                        // 如果另一个实例正在运行，则与其通信然后退出。
                        var client = new CommandsService.CommandsServiceClient(new NamedPipeChannel(".", Constants.SingleInstance.GrpcPipeServerName));
                        var request = new AutomationCommandRequest();
                        // 如果没有参数，假定用户通过图标打开并显示界面。
                        request.Args.AddRange(commandArgs.Length != 0 ? commandArgs : ["--showApp", "true"]);
                        _ = client.AutomationCommandAsync(request);
                    }
                    catch (Exception e)
                    {
                        _ = MessageBox.Show($"Failed to communicate with Core:\n{e.Message}", "Lively Wallpaper");
                    }
                    QuitApp();
                    return;
                }
            }
            catch (AbandonedMutexException e)
            {
                // 如果线程在持有互斥体时终止，则该互斥体被视为已放弃。
                // 互斥体的状态会被设置为已发出信号，下一个等待的线程将获得所有权。
                // 参考：https://learn.microsoft.com/en-us/dotnet/api/system.threading.mutex?view=net-8.0
                Debug.WriteLine(e.Message);
            }
            // 在同一线程上调用释放。
            this.Exit += (_, _) => ReleaseMutex();
            // 在配置服务之前解析命令（如果有）
            if (commandArgs.Length != 0)
            {
                var opts = new ScreenSaverOptions();
                Parser.Default.ParseArguments<ScreenSaverOptions>(commandArgs)
                    .WithParsed((x) => opts = x)
                    .WithNotParsed((x) => Debug.WriteLine(x));

                if (opts.ShowExclusive != null)
                    IsExclusiveScreensaverMode = opts.ShowExclusive == true && !PackageUtil.IsRunningAsPackaged;
            }

            SetupUnhandledExceptionLogging();
            Logger.Info(LogUtil.GetHardwareInfo());

            //App() -> OnStartup() -> App.Startup 事件。
            _serviceProvider = ConfigureServices();
            var userSettings = Services.GetRequiredService<IUserSettingsService>();
            grpcServer = ConfigureGrpcServer();

            try
            {
                // 运行启动任务。
                Services.GetRequiredService<AppInitializer>().Run();
                // 设置应用程序语言。
                Services.GetRequiredService<IResourceService>().SetCulture(userSettings.Settings.Language);
                Services.GetRequiredService<WndProcMsgWindow>().Show();
                Services.GetRequiredService<RawInputMsgWindow>().Show();
                Services.GetRequiredService<IPlayback>().Start();
                Services.GetRequiredService<ISystray>();
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                MessageBox.Show(ex.ToString(), ex.Message, MessageBoxButton.OK, MessageBoxImage.Error);
                QuitApp();
                return;
            }

            Services.GetRequiredService<WndProcMsgWindow>().WindowMessageReceived += (s, args) =>
            {
                if (args.Message == (uint)NativeMethods.WM.ENDSESSION)
                {
                    QuitApp();
                }
                else if (args.Message == (uint)NativeMethods.WM.QUERYENDSESSION)
                {
                    // ENDSESSION_CLOSEAPP
                    if (args.LParam != IntPtr.Zero && args.LParam == (IntPtr)0x00000001)
                    {
                        ReleaseMutex();
                        //应用正在被查询是否可以关闭以进行更新。
                        _ = NativeMethods.RegisterApplicationRestart(
                            null,
                            (int)NativeMethods.RestartFlags.RESTART_NO_CRASH |
                            (int)NativeMethods.RestartFlags.RESTART_NO_HANG |
                            (int)NativeMethods.RestartFlags.RESTART_NO_REBOOT);

                        args.Result = (IntPtr)1;
                    }
                }
            };

            // 系统通知。
            Services.GetRequiredService<IDesktopCore>().WallpaperError += (s, e) =>
            {
                if (!Services.GetRequiredService<IRunnerService>().IsVisibleUI)
                    Services.GetRequiredService<ISystray>().ShowBalloonNotification(4000, Lively.Properties.Resources.TextError, e.Message);
            };

            if (IsExclusiveScreensaverMode)
            {
                Logger.Info("Starting in exclusive screensaver mode, skipping wallpaper restore..");
                var screenSaverService = Services.GetRequiredService<IScreensaverService>();
                screenSaverService.Stopped += (_, _) => {
                    App.QuitApp();
                };
                // 自定义主题资源此时尚未就绪，确保不要调用任何使用它的窗口或控件。
                _ = screenSaverService.StartAsync(false);
            }
            else
            {
                // 恢复上次运行时的壁纸。
                Services.GetRequiredService<IDesktopCore>().RestoreWallpaper();
            }

            // 显示首次运行设置向导。
            if (userSettings.Settings.IsFirstRun)
                Services.GetRequiredService<IRunnerService>().ShowUI();

            if (userSettings.Settings.SystemTaskbarTheme != TaskbarTheme.none)
                Services.GetRequiredService<ITransparentTbService>().Start(userSettings.Settings.SystemTaskbarTheme);

            _ = WindowsStartup.TrySetStartup(userSettings.Settings.Startup);

            // 需要在启动的稍后阶段加载主题以进行更新。
            this.Startup += (s, e) => {
                ChangeTheme(userSettings.Settings.ApplicationTheme);
            };

            //Ref: https://github.com/Kinnara/ModernWpf/blob/master/ModernWpf/Helpers/ColorsHelper.cs
            Microsoft.Win32.SystemEvents.UserPreferenceChanged += (s, e) => {
                if (e.Category == Microsoft.Win32.UserPreferenceCategory.General)
                {
                    if (userSettings.Settings.ApplicationTheme == Models.Enums.AppTheme.Auto)
                    {
                        ChangeTheme(Models.Enums.AppTheme.Auto);
                    }
                }
            };

            this.SessionEnding += (s, e) => {
                if (e.ReasonSessionEnding == ReasonSessionEnding.Shutdown || e.ReasonSessionEnding == ReasonSessionEnding.Logoff)
                {
                    e.Cancel = true;
                    QuitApp();
                }
            };

            var appUpdater = Services.GetRequiredService<IAppUpdaterService>();
            appUpdater.UpdateChecked += AppUpdateChecked;
            _ = appUpdater.CheckUpdate(30 * 1000);
            appUpdater.Start();
        }

        private IServiceProvider ConfigureServices()
        {
            //TODO: 日志抽象。
            var provider = new ServiceCollection()
                // 单例
                .AddSingleton<IUserSettingsService, UserSettingsService>()
                .AddSingleton<IDesktopCore, WinDesktopCore>()
                .AddSingleton<IWatchdogService, WatchdogProcess>()
                .AddSingleton<IDisplayManager, DisplayManager>()
                .AddSingleton<IScreensaverService, ScreensaverService>()
                .AddSingleton<IPlayback, Playback>()
                .AddSingleton<IRunnerService, RunnerService>()
                .AddSingleton<ISystray, Systray>()
                .AddSingleton<IAppUpdaterService, GithubUpdaterService>()
                .AddSingleton<ITransparentTbService, TranslucentTBService>()
                .AddSingleton<RawInputMsgWindow>()
                .AddSingleton<WndProcMsgWindow>()
                .AddSingleton<WinDesktopCoreServer>()
                .AddSingleton<DisplayManagerServer>()
                .AddSingleton<UserSettingsServer>()
                .AddSingleton<CommandsServer>()
                .AddSingleton<AppUpdateServer>()
                .AddSingleton<IResourceService, ResourceService>()
                .AddSingleton<IWindowService, WindowService>()
                // 瞬态
                .AddTransient<AppInitializer>()
                .AddTransient<LibraryPreviewViewModel>()
                .AddTransient<DiagnosticViewModel>()
                .AddTransient<IWallpaperLibraryFactory, WallpaperLibraryFactory>()
                .AddTransient<IWallpaperPluginFactory, WallpaperPluginFactory>()
                .AddTransient<ILivelyPropertyFactory, LivelyPropertyFactory>()
                .AddTransient<IWebView2UserDataFactory, WebView2UserDataFactory>()
                //.AddTransient<IScreenRecorder, ScreenRecorderlibScreen>()
                .AddTransient<ICommandHandler, CommandHandler>()
                .AddTransient<IDownloadService, HttpDownloadService>()
                //https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests
                .AddHttpClient()
                //.AddTransient<SetupView>()
                /*
                .AddLogging(loggingBuilder =>
                {
                    // configure Logging with
                NLog
                    loggingBuilder.ClearProviders();
                    loggingBuilder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
                    loggingBuilder.AddNLog("Nlog.config");
                })
                */
                .BuildServiceProvider();

            return provider;
        }

        private NamedPipeServer ConfigureGrpcServer()
        {
            var server = new NamedPipeServer(Constants.SingleInstance.GrpcPipeServerName);
            DesktopService.BindService(server.ServiceBinder, Services.GetRequiredService<WinDesktopCoreServer>());
            Grpc.Common.Proto.Settings.SettingsService.BindService(server.ServiceBinder, Services.GetRequiredService<UserSettingsServer>());
            DisplayService.BindService(server.ServiceBinder, Services.GetRequiredService<DisplayManagerServer>());
            CommandsService.BindService(server.ServiceBinder, Services.GetRequiredService<CommandsServer>());
            UpdateService.BindService(server.ServiceBinder, Services.GetRequiredService<AppUpdateServer>());
            server.Start();

            return server;
        }

        /// <summary>
        /// 实际的应用主题，不允许 Auto。
        /// </summary>
        private static Models.Enums.AppTheme currentTheme = Models.Enums.AppTheme.Dark;
        public static void ChangeTheme(Models.Enums.AppTheme theme)
        {
            theme = theme == Models.Enums.AppTheme.Auto ? ThemeUtil.GetWindowsTheme() : theme;
            if (currentTheme == theme)
                return;

            Uri uri = theme switch
            {
                Models.Enums.AppTheme.Light => new Uri("Themes/Light.xaml", UriKind.Relative),
                Models.Enums.AppTheme.Dark => new Uri("Themes/Dark.xaml", UriKind.Relative),
                _ => new Uri("Themes/Dark.xaml", UriKind.Relative)
            };

            try
            {
                // WPF 主题
                ResourceDictionary resourceDict = Application.LoadComponent(uri) as ResourceDictionary;
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(resourceDict);
                // 托盘主题
                Services.GetRequiredService<ISystray>().SetTheme(theme);
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
            Logger.Info($"Theme changed: {theme}");
            currentTheme = theme;
        }

        private void AppUpdateChecked(object sender, AppUpdaterEventArgs e)
        {
            _ = Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(delegate
            {
                Logger.Info($"AppUpdate status: {e.UpdateStatus}");
                if (e.UpdateStatus != AppUpdateStatus.available || updateNotifyAmt <= 0)
                    return;

                updateNotifyAmt--;
                // 如果界面可见则跳过（改为在应用内显示。）
                if (!Services.GetRequiredService<IRunnerService>().IsVisibleUI)
                {
                    Services.GetRequiredService<ISystray>().ShowBalloonNotification(4000,
                        "Lively Wallpaper",
                        Lively.Properties.Resources.TextUpdateAvailable);
                }
            }));
        }

        private void SetupUnhandledExceptionLogging()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                LogUnhandledException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");

            Dispatcher.UnhandledException += (s, e) =>
                LogUnhandledException(e.Exception, "Application.Current.DispatcherUnhandledException");

            //ref: https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception?redirectedfrom=MSDN&view=net-6.0
            TaskScheduler.UnobservedTaskException += (s, e) => {
                //LogUnhandledException(e.Exception, "TaskScheduler.UnobservedTaskException");
            };
        }

        private void LogUnhandledException(Exception exception, string source) => Logger.Error(exception);

        public static bool AcquireMutex()
        {
            mutex = new Mutex(true, Constants.SingleInstance.UniqueAppName, out bool mutexCreated);
            if (!mutexCreated)
            {
                mutex = null;
                return false;
            }
            return true;
        }

        public static void ReleaseMutex()
        {
            mutex?.ReleaseMutex();
            mutex?.Close();
            mutex = null;
        }

        public static void QuitApp()
        {
            try
            {
                ((ServiceProvider)App.Services)?.Dispose();
            }
            catch (InvalidOperationException) { /* 未初始化 */ }
            ((App)Current).grpcServer?.Dispose();
            // 关闭操作需要从调度器调用。
            Application.Current.Dispatcher.Invoke(Application.Current.Shutdown);
        }
    }
}
