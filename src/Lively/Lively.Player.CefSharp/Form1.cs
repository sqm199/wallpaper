using CefSharp;
using CefSharp.SchemeHandler;
using CefSharp.WinForms;
using CommandLine;
using Lively.Common.Extensions;
using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.JsonConverters;
using Lively.Common.Services;
using Lively.Models.Enums;
using Lively.Models.Message;
using Lively.Player.CefSharp.Extensions.CefSharp;
using Lively.Player.CefSharp.Extensions.CefSharp.DevTools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lively.Player.CefSharp
{
    public partial class Form1 : Form
    {
        private bool isPaused = false;
        private ChromiumWebBrowser chromeBrowser;
        private StartArgs startArgs;

        private bool initializedServices = false; //延迟 API 初始化直到页面加载完成
        private IHardwareUsageService hardwareUsageService;
        private IAudioVisualizerService audioVisualizerService;
        private INowPlayingService nowPlayingService;
        private int cefD3DRenderingSubProcessId;

        private AppTheme SystemTheme { get; } = ThemeUtil.GetWindowsTheme();
        private bool IsDebugging { get; } = BuildInfoUtil.IsDebugBuild();

        public Form1()
        {
            InitializeComponent();
            if (IsDebugging)
            {
                startArgs = new StartArgs
                {
                    // .html 完整路径
                    Url = "https://google.com/",
                    //在线或本地（文件）
                    Type = WebPageType.online,
                    // LivelyProperties.json 路径（如果有）
                    Properties = @"",
                    SysInfo = false,
                    NowPlaying = false,
                    AudioVisualizer = false,
                    PauseEvent = false
                };

                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Normal;
                this.StartPosition = FormStartPosition.Manual;
                this.Size = new Size(1920, 1080);
                this.ShowInTaskbar = true;
                this.MaximizeBox = true;
                this.MinimizeBox = true;
            }
            else
            {
                Parser.Default.ParseArguments<StartArgs>(Environment.GetCommandLineArgs())
                    .WithParsed((x) => startArgs = x)
                    .WithNotParsed(HandleParseError);

                this.WindowState = FormWindowState.Minimized;
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(-9999, 0);

                if (startArgs.Geometry != null)
                {
                    var msg = startArgs.Geometry.Split('x');
                    if (msg.Length >= 2 && int.TryParse(msg[0], out int width) && int.TryParse(msg[1], out int height))
                    {
                        this.Size = new Size(width, height);
                    }
                }

                var darkColor = Color.FromArgb(30, 30, 30);
                var lightColor = Color.FromArgb(240, 240, 240);
                this.BackColor = startArgs.Theme switch
                {
                    AppTheme.Auto => SystemTheme == AppTheme.Dark ? darkColor : lightColor,
                    AppTheme.Light => lightColor,
                    AppTheme.Dark => darkColor,
                    _ => darkColor,
                };
            }

            try 
            {
                InitializeCefSharp();
            }
            catch (Exception ex) {
                ex.SendError(SendToParent, "Failed to initialize CefSharp");
            }
            finally {
                _ = ListenToParent();
            }
        }

        // 从任务视图和任务栏中隐藏。
        // ShowInTaskbar = true 不会创建 TOOLWINDOW。
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                return cp;
            }
        }

        private void HandleParseError(IEnumerable<Error> errs)
        {
            if (errs != null)
                string.Join(Environment.NewLine, errs).SendError(SendToParent, "Error parsing launch arguments");

            // ERROR_INVALID_PARAMETER
            // 参考：<https://learn.microsoft.com/en-us/windows/win32/debug/system-error-codes--0-499->
            Environment.Exit(87);
        }

        /// <summary>
        /// 标准 I/O 重定向，用于与 lively 通信。
        /// </summary>
        public async Task ListenToParent()
        {
            if (IsDebugging)
                return;

            var reader = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
            try
            {
                await Task.Run(async () =>
                {
                    while (true)
                    {
                        // 由于 UTF8 向后兼容，对于非 Unicode 字符，没有此读取器也能正常工作。
                        string text = await reader.ReadLineAsync();
                        if (startArgs.VerboseLog)
                            Console.WriteLine(text);

                        if (string.IsNullOrEmpty(text))
                        {
                            //当重定向流关闭时，会向事件处理程序发送一个空行。 
                            break;
                        }
                        else
                        {
                            try
                            {
                                var obj = JsonConvert.DeserializeObject<IpcMessage>(text, new JsonSerializerSettings() { Converters = { new IpcMessageConverter() } });
                                if (obj.Type == MessageType.cmd_close)
                                    break;

                                // 确保所有处理都在同一线程上进行。
                                this.Invoke((Action)(async () =>
                                {
                                    try
                                    {
                                        await ProcessMessage(obj);
                                    }
                                    catch (Exception ie1)
                                    {
                                        ie1.SendError(SendToParent);
                                    }
                                }));
                            }
                            catch (Exception ie2)
                            {
                                ie2.SendError(SendToParent);
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                ex.SendError(SendToParent);
            }
            finally
            {
                reader?.Dispose();
                Application.Exit();
            }
        }

        private async Task ProcessMessage(IpcMessage obj)
        {
            switch (obj.Type)
            {
                case MessageType.cmd_reload:
                    chromeBrowser?.Reload(true);
                    break;
                case MessageType.cmd_suspend:
                    HandleSuspend();
                    break;
                case MessageType.cmd_resume:
                    HandleResume();
                    break;
                case MessageType.cmd_volume:
                    var vc = (LivelyVolumeCmd)obj;
                    chromeBrowser.GetBrowserHost()?.SetAudioMuted(vc.Volume == 0);
                    break;
                case MessageType.cmd_screenshot:
                    var success = true;
                    var scr = (LivelyScreenshotCmd)obj;
                    try
                    {
                        await chromeBrowser.CaptureScreenshot(scr.Format, scr.FilePath);
                    }
                    catch (Exception ie)
                    {
                        success = false;
                        ie.SendError(SendToParent, "Failed to capture screenshot");
                    }
                    finally
                    {
                        SendToParent(new LivelyMessageScreenshot()
                        {
                            FileName = Path.GetFileName(scr.FilePath),
                            Success = success
                        });
                    }
                    break;
                case MessageType.lp_slider:
                    var sl = (LivelySlider)obj;
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", sl.Name, sl.Value);
                    break;
                case MessageType.lp_textbox:
                    var tb = (LivelyTextBox)obj;
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", tb.Name, tb.Value);
                    break;
                case MessageType.lp_dropdown:
                    var dd = (LivelyDropdown)obj;
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", dd.Name, dd.Value);
                    break;
                case MessageType.lp_cpicker:
                    var cp = (LivelyColorPicker)obj;
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", cp.Name, cp.Value);
                    break;
                case MessageType.lp_chekbox:
                    var cb = (LivelyCheckbox)obj;
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", cb.Name, cb.Value);
                    break;
                case MessageType.lp_fdropdown:
                    var fd = (LivelyFolderDropdown)obj;
                    var filePath = fd.Value is null ? null : Path.Combine(Path.GetDirectoryName(startArgs.Url), fd.Value);
                    chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", fd.Name, File.Exists(filePath) ? fd.Value : null);
                    break;
                case MessageType.lp_button:
                    var btn = (LivelyButton)obj;
                    if (btn.IsDefault)
                    {
                        RestoreLivelyProperties(startArgs.Properties);
                    }
                    else
                    {
                        chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", btn.Name, true);
                    }
                    break;
                case MessageType.lsp_perfcntr:
                    if (chromeBrowser.CanExecuteJavascriptInMainFrame) //如果 JS 上下文已就绪
                    {
                        chromeBrowser.ExecuteScriptAsync("livelySystemInformation", JsonConvert.SerializeObject(((LivelySystemInformation)obj).Info, Formatting.Indented));
                    }
                    break;
                case MessageType.lsp_nowplaying:
                    if (chromeBrowser.CanExecuteJavascriptInMainFrame)
                    {
                        chromeBrowser.ExecuteScriptAsync("livelyCurrentTrack", JsonConvert.SerializeObject(((LivelySystemNowPlaying)obj).Info, Formatting.Indented));
                    }
                    break;
                case MessageType.cmd_close:
                    // 由调用方处理。
                    break;
            }
        }

        private void HandleSuspend()
        {
            SuspendRenderingSubProcess();
            if (chromeBrowser.CanExecuteJavascriptInMainFrame && startArgs.PauseEvent && !isPaused) //如果 JS 上下文已就绪
            {
                chromeBrowser.ExecuteScriptAsync("livelyWallpaperPlaybackChanged",
                    JsonConvert.SerializeObject(new WallpaperPlaybackState() { IsPaused = true }),
                    Formatting.Indented);
            }
            isPaused = true;
        }

        private void HandleResume()
        {
            ResumeRenderingSubProcess();
            if (chromeBrowser.CanExecuteJavascriptInMainFrame && isPaused)
            {
                if (startArgs.PauseEvent)
                {
                    chromeBrowser.ExecuteScriptAsync("livelyWallpaperPlaybackChanged",
                        JsonConvert.SerializeObject(new WallpaperPlaybackState() { IsPaused = false }),
                        Formatting.Indented);
                }

                if (startArgs.NowPlaying)
                {
                    //更新媒体状态
                    chromeBrowser.ExecuteScriptAsync("livelyCurrentTrack", JsonConvert.SerializeObject(nowPlayingService?.CurrentTrack, Formatting.Indented));
                }
            }
            isPaused = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            audioVisualizerService?.Dispose();
            hardwareUsageService?.Stop();
            nowPlayingService?.Stop();
            chromeBrowser?.Dispose();
            Cef.Shutdown();
        }

        private void SendToParent(IpcMessage obj)
        {
            if (!IsDebugging)
                Console.WriteLine(JsonConvert.SerializeObject(obj));

            Debug.WriteLine(JsonConvert.SerializeObject(obj));
        }

        /// <summary>
        /// 启动并加载 cef 实例。
        /// </summary>
        public void InitializeCefSharp()
        {
            CefSettings settings = new CefSettings
            {
                // 禁止 chromium 解析全局命令行。
                // 参考：https://github.com/cefsharp/CefSharp/discussions/4618
                CommandLineArgsDisabled = true,
                // 需要 >120.1.80，否则多实例时会崩溃。
                // 参考：https://github.com/cefsharp/CefSharp/issues/4668
                RootCachePath = Path.Combine(Path.GetTempPath(), "Lively Wallpaper", "CEF", Path.GetRandomFileName())
            };
            //参考：https://magpcss.org/ceforum/apidocs3/projects/(default)/_cef_browser_settings_t.html#universal_access_from_file_urls
            //settings.CefCommandLineArgs.Add("allow-universal-access-from-files", "1"); //不安全，仅用于测试！
            if (startArgs.Volume == 0)
                settings.CefCommandLineArgs.Add("mute-audio", "1");
            //自动播放视频而不静音（覆盖默认的 cef 行为。）
            settings.CefCommandLineArgs.Add("autoplay-policy", "no-user-gesture-required");
            //禁用 smtc
            settings.CefCommandLineArgs.Add("disable-features", "HardwareMediaKeyHandling");
            settings.LogFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lively Wallpaper", "Cef", "logfile.txt");

            if (!string.IsNullOrWhiteSpace(startArgs.DebugPort) && int.TryParse(startArgs.DebugPort, out int value))
                settings.RemoteDebuggingPort = value;

            if (!string.IsNullOrWhiteSpace(startArgs.CachePath))
                settings.CachePath = startArgs.CachePath;
            else
                //即使未设置磁盘 CachePath 也总会创建 GPUCache！
                settings.CefCommandLineArgs.Add("disable-gpu-shader-disk-cache");

            switch (startArgs.Type)
            {
                case WebPageType.online:
                    Cef.Initialize(settings);
                    var (contentType, id) = WebContentUtil.GetContentType(startArgs.Url);
                    switch (contentType)
                    {
                        case WebContentType.shadertoy:
                            {
                                chromeBrowser = new ChromiumWebBrowser();
                                chromeBrowser.Load($"https://www.shadertoy.com/embed/{id}?gui=false&t=10&paused=false&muted=true");
                            }
                            break;
                        case WebContentType.youtube:
                            {
                                chromeBrowser = new ChromiumWebBrowser
                                {
                                    RequestHandler = new YoutubeRequestHandler()
                                };
                                chromeBrowser.Load($"https://www.youtube.com/embed/{id}?version=3&rel=0&autoplay=1&loop=1&controls=0&playlist={id}");
                            }
                            break;
                        case WebContentType.generic:
                            {
                                chromeBrowser = new ChromiumWebBrowser(startArgs.Url);
                            }
                            break;
                        case WebContentType.none:
                            {
                                "Failed to parse url".SendError(SendToParent);
                                throw new ArgumentException(startArgs.Url);
                            }
                        default:
                            throw new NotImplementedException();
                    }
                    break;
                case WebPageType.local:
                    {
                        settings.RegisterScheme(new CefCustomScheme
                        {
                            SchemeName = "localfolder",
                            IsFetchEnabled = true,
                            SchemeHandlerFactory = new FolderSchemeHandlerFactory
                            (
                                rootFolder: Path.GetDirectoryName(startArgs.Url),
                                hostName: Path.GetFileName(startArgs.Url),
                                defaultPage: Path.GetFileName(startArgs.Url)//"index.html" // 默认将使用 index.html
                            )

                        });
                        Cef.Initialize(settings);
                        chromeBrowser = new ChromiumWebBrowser($"localfolder://{Path.GetFileName(startArgs.Url)}");
                    }
                    break;
                default:
                    throw new NotImplementedException();
            }

            //禁用 cef 右键上下文菜单。
            chromeBrowser.MenuHandler = new MenuHandler();
            //禁止链接在新的 cef 窗口中打开。
            chromeBrowser.LifeSpanHandler = new PopUpHandle();

            this.Controls.Add(chromeBrowser);
            chromeBrowser.Dock = DockStyle.Fill;

            chromeBrowser.IsBrowserInitializedChanged += ChromeBrowser_IsBrowserInitializedChanged1;
            chromeBrowser.LoadingStateChanged += ChromeBrowser_LoadingStateChanged;
            chromeBrowser.LoadError += ChromeBrowser_LoadError;
            chromeBrowser.TitleChanged += ChromeBrowser_TitleChanged;
            chromeBrowser.ConsoleMessage += ChromeBrowser_ConsoleMessage;
        }

        private void ChromeBrowser_ConsoleMessage(object sender, ConsoleMessageEventArgs e)
        {
            $"{e.Message}, source: {e.Source} ({e.Line})".SendConsole(SendToParent);
        }

        private void ChromeBrowser_TitleChanged(object sender, TitleChangedEventArgs e)
        {
            this.Invoke((MethodInvoker)(() => this.Text = e.Title));
        }

        private void ChromeBrowser_LoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            if (e.IsLoading)
                return;

            // 等待加载完成以创建窗口。
            if (!chromeBrowser.TryGetCefD3DRenderingSubProcessId(out cefD3DRenderingSubProcessId))
                "Failed to retrieve GetCefD3DRenderingSubProcessId".SendError(SendToParent);

            switch (startArgs.Type)
            {
                case WebPageType.online:
                    {
                        switch (WebContentUtil.GetContentType(startArgs.Url).ContentType)
                        {
                            case WebContentType.shadertoy:
                                _ = chromeBrowser.TryHideShaderToyGui();
                                break;
                        }
                    }
                    break;
                case WebPageType.local:
                    RestoreLivelyProperties(startArgs.Properties);
                    break;
            }
            SendToParent(new LivelyMessageWallpaperLoaded() { Success = true });

            if (!initializedServices)
            {
                initializedServices = true;
                if (startArgs.AudioVisualizer)
                {
                    audioVisualizerService = new NAudioVisualizerService();
                    audioVisualizerService.AudioDataAvailable += (s, data) =>
                    {
                        try
                        {
                            if (isPaused)
                                return;

                            if (chromeBrowser.CanExecuteJavascriptInMainFrame) //如果 JS 上下文已就绪
                            {
                                chromeBrowser.ExecuteScriptAsyncEx("livelyAudioListener", data);
                            }
                        }
                        catch (Exception)
                        {
                            //TODO
                        }
                    };
                    audioVisualizerService.Start(startArgs.AudioVisualizerDeviceId);
                }

                if (startArgs.NowPlaying)
                {
                    nowPlayingService = new NpsmNowPlayingService();
                    nowPlayingService.NowPlayingTrackChanged += (s, data) => {
                        try
                        {
                            if (isPaused)
                                return;

                            if (chromeBrowser.CanExecuteJavascriptInMainFrame) //如果 JS 上下文已就绪
                            {
                                chromeBrowser.ExecuteScriptAsync("livelyCurrentTrack", JsonConvert.SerializeObject(data, Formatting.Indented));
                            }
                        }
                        catch (Exception ex)
                        {
                            //TODO

                        }
                    };
                    nowPlayingService.Start();
                }

                if (startArgs.SysInfo)
                {
                    hardwareUsageService = new HardwareUsageService();
                    hardwareUsageService.HWMonitor += (s, data) =>
                    {
                        try
                        {
                            if (isPaused)
                                return;

                            if (chromeBrowser.CanExecuteJavascriptInMainFrame) //如果 JS 上下文已就绪
                            {
                                chromeBrowser.ExecuteScriptAsync("livelySystemInformation", JsonConvert.SerializeObject(data, Formatting.Indented));
                            }
                        }
                        catch
                        {
                            //TODO
                        }
                    };
                    hardwareUsageService.Start();
                }
            }
        }

        private void RestoreLivelyProperties(string propertyPath)
        {
            try
            {
                _ = LivelyPropertyUtil.LoadProperty(propertyPath, Path.GetDirectoryName(startArgs.Url), (key, value) =>
                {
                    if (chromeBrowser.CanExecuteJavascriptInMainFrame)
                        chromeBrowser.ExecuteScriptAsync("livelyPropertyListener", key, value);

                    return Task.FromResult(0);
                });
            }
            catch (Exception ex)
            {
                ex.SendError(SendToParent);
            }
        }

        private async void ChromeBrowser_IsBrowserInitializedChanged1(object sender, EventArgs e)
        {
            //将 cefsharp 句柄发送给 lively。（这是本应用的子进程，因此仅搜索 process.mainwindowhandle 没有用。）
            SendToParent(new LivelyMessageHwnd()
            {
                Hwnd = chromeBrowser.GetBrowser().GetHost().GetWindowHandle().ToInt32()
            });


            try
            {
                var pageTheme = startArgs.Theme == AppTheme.Auto ? SystemTheme : startArgs.Theme;
                if (pageTheme == AppTheme.Dark)
                {
                    // 参考：https://github.com/cefsharp/CefSharp/discussions/3955
                    using var devToolsClient = chromeBrowser.GetDevToolsClient();
                    await devToolsClient.Emulation.SetAutoDarkModeOverrideAsync(true);
                }
            }
            catch (Exception ex)
            {
                ex.SendError(SendToParent, "Failed to set page theme");
            }
        }

        private void ChromeBrowser_LoadError(object sender, LoadErrorEventArgs e)
        {
            Debug.WriteLine("Error Loading Page:-" + e.ErrorText);  //ERR_BLOCKED_BY_RESPONSE，可能是 youtube.com 缺少音视频编解码器导致的错误？
            if (startArgs.Type == WebPageType.local || e.ErrorCode == CefErrorCode.Aborted || e.ErrorCode == (CefErrorCode)(-27))//e.ErrorCode == CefErrorCode.NameNotResolved || e.ErrorCode == CefErrorCode.InternetDisconnected   || e.ErrorCode == CefErrorCode.NetworkAccessDenied || e.ErrorCode == CefErrorCode.NetworkIoSuspended)
            {
                //忽略某些错误。
                return;
            }
            chromeBrowser.LoadHtml(@"<head> <meta charset=""utf - 8""> <title>Error</title>  <style>
            * { line-height: 1.2; margin: 0; } html { display: table; font-family: sans-serif; height: 100%; text-align: center; width: 100%; } body { background-color: #252525; display:
            table-cell; vertical-align: middle; margin: 2em auto; } h1 { color: #e5e5e5; font-size: 2em; font-weight: 400; } p { color: #cccccc; margin: 0 auto; width: 280px; } .url{color: #e5e5e5; position: absolute; margin: 16px; right: 0; top: 0; } @media only
            screen and (max-width: 280px) { body, p { width: 95%; } h1 { font-size: 1.5em; margin: 0 0 0.3em; } } </style></head><body><div class=""url"">" + startArgs.Url + "</div> <h1>Unable to load webpage :'(</h1> <p>" + e.ErrorText + "</p></body></html>");
            //chromeBrowser.LoadHtml(@"<body style=""background-color:black;""><h1 style = ""color:white;"">Error Loading webpage:" + e.ErrorText + "</h1></body>");            
        }

        /// <summary>
        /// 通过分离调试器来恢复已挂起的 CEF Direct3D 渲染子进程。
        /// 必须在之前附加调试器的同一线程上调用，因为调试器状态是线程相关的。
        /// </summary>
        private void ResumeRenderingSubProcess()
        {
            if (cefD3DRenderingSubProcessId == 0)
                return;

            _ = NativeMethods.DebugActiveProcessStop((uint)cefD3DRenderingSubProcessId);
        }

        /// <summary>
        /// 通过附加调试器来挂起 CEF Direct3D 渲染子进程。
        /// 必须在同一线程上调用，以确保之后能够正确分离。
        /// </summary>
        private void SuspendRenderingSubProcess()
        {
            // "System Idle Process" 的进程 ID 为 0，Kernel 为 1。
            if (cefD3DRenderingSubProcessId == 0)
                return;

            // DebugSetProcessKillOnExit 默认为 TRUE。
            // 参考：https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-debugsetprocesskillonexit
            _ = NativeMethods.DebugActiveProcess((uint)cefD3DRenderingSubProcessId);
        }

        private sealed class WallpaperPlaybackState
        {
            public bool IsPaused { get; set; }
        }
    }
}
