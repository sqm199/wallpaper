using ImageMagick;
using Lively.Common;
using Lively.Common.Exceptions;
using Lively.Common.Extensions;
using Lively.Common.Helpers;
using Lively.Common.Helpers.IPC;
using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.LivelyControls;
using Lively.Models.Message;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace Lively.Core.Wallpapers
{
    /// <summary>
    /// Mpv 视频播放器
    /// <br>参考资料：</br>
    /// <br> https://github.com/mpv-player/mpv/blob/master/DOCS/man/ipc.rst </br>
    /// <br> https://mpv.io/manual/master/  </br>
    /// </summary>
    public class VideoMpvPlayer : IWallpaper
    {
        /// <summary>
        /// Mpv 播放器 json ipc 命令。
        /// </summary>
        private class MpvCommand
        {
            [JsonProperty("command")]
            public List<object> Command { get; } = new List<object>();
        }

        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly CancellationTokenSource ctsProcessWait = new();
        private Task<IntPtr> processWaitTask;
        private readonly Process process;
        private readonly int timeOut;
        private readonly string ipcServerName;
        private bool isVideoStopped;
        private static int globalCount;
        private readonly int uniqueId;
        private int? exitCode;

        public event EventHandler Exited;
        public event EventHandler Loaded;

        public string LivelyPropertyCopyPath { get; }

        public bool IsLoaded { get; private set; } = false;

        public int? Pid { get; private set; } = null;

        public WallpaperType Category => Model.LivelyInfo.Type;

        public LibraryModel Model { get; }

        public IntPtr Handle { get; private set; }

        public IntPtr InputHandle => IntPtr.Zero;

        public DisplayMonitor Screen { get; set; }

        public bool IsExited { get; private set; }

        public VideoMpvPlayer(string path,
            LibraryModel model,
            DisplayMonitor display,
            string livelyPropertyPath,
            bool isHwAccel = true,
            bool isWindowed = false,
            TargetColorspaceHintMode colorSpaceMode = TargetColorspaceHintMode.target)
        {
            LivelyPropertyCopyPath = livelyPropertyPath;

            ipcServerName = "mpvsocket" + Path.GetRandomFileName();
            var configDir = GetConfigDir();

            var cmdArgs = new StringBuilder();
            // 启动音量为 0
            cmdArgs.Append("--volume=0 ");
            // 禁用进度消息，参考：https://mpv.io/manual/master/#options-msg-level
            cmdArgs.Append("--msg-level=all=info ");
            // 替代方案：--loop-file=inf
            cmdArgs.Append("--loop-file ");
            // 媒体结束后不关闭
            cmdArgs.Append("--keep-open ");
            // 禁用 SystemMediaTransportControls，2024 年 7 月的变更：https://github.com/mpv-player/mpv/pull/14338
            cmdArgs.Append("--media-controls=no ");
            //在 (-9999,0) 处打开窗口
            cmdArgs.Append("--geometry=-9999:0 ");
            // 始终创建 GUI 窗口
            cmdArgs.Append("--force-window=yes ");
            // 点击时不移动窗口
            cmdArgs.Append("--no-window-dragging ");
            // 一段时间后不隐藏光标。
            cmdArgs.Append("--cursor-autohide=no ");
            // 启动时不被聚焦
            cmdArgs.Append("--window-minimized=yes ");
            // 允许 Windows 屏幕保护程序
            cmdArgs.Append("--stop-screensaver=no ");
            // 禁用 mpv 默认（内置）按键绑定
            cmdArgs.Append("--input-default-bindings=no ");
            // Win11 24H2 和新版 mpv 构建的对齐修复，参考：https://github.com/rocksdanister/lively/issues/2415
            cmdArgs.Append(!isWindowed ? "--no-border " : "--border=yes ");
            // 允许 mpv 接收视频输出驱动报告的指针事件。使用 OSC 或选择 DVD 菜单中的按钮所必需。 
            cmdArgs.Append("--input-cursor=no ");
            // 屏幕控制器可见性
            cmdArgs.Append("--no-osc ");
            // 替代方案：--input-ipc-server=\\.\pipe\
            cmdArgs.Append("--input-ipc-server=" + ipcServerName + " ");
            // 用于提高清晰度的整数缩放器
            cmdArgs.Append(model.LivelyInfo.Type == WallpaperType.gif ? "--scale=nearest " : " ");
            // GPU 解码偏好
            cmdArgs.Append(isHwAccel ? "--hwdec=auto-safe " : "--hwdec=no ");
            // 选择用于 --target-colorspace-hint 的元数据，需要 gpu-next vo。
            cmdArgs.Append($"--target-colorspace-hint-mode={GetMpvTargetColorSpace(colorSpaceMode)} ");
            // 避免使用全局配置文件 %APPDATA%\mpv\mpv.conf
            cmdArgs.Append(configDir is not null ? "--config-dir=" + "\"" + configDir + "\" " : "--no-config ");
            // 文件或在线视频流路径
            cmdArgs.Append("\"" + path + "\"");

            this.process = new Process()
            {
                EnableRaisingEvents = true,
                StartInfo = new ProcessStartInfo
                {
                    FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.MpvPath),
                    UseShellExecute = false,
                    RedirectStandardError = false,
                    RedirectStandardInput = false,
                    RedirectStandardOutput = true,
                    WorkingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.MpvDir),
                    Arguments = cmdArgs.ToString(),
                },
            };
            this.Model = model;
            this.Screen = display;
            this.timeOut = 20000;

            //用于记录日志
            uniqueId = globalCount++;
        }

        public async void Close()
        {
            if (IsExited)
                return;

            ctsProcessWait.TaskWaitCancel();
            while (!processWaitTask.IsTaskWaitCompleted())
                await Task.Delay(1);

            // Proc.CloseMainWindow() 不起作用？
            SendMessage("{\"command\":[\"quit\"]}\n");
        }

        public void Play()
        {
            if (isVideoStopped)
            {
                isVideoStopped = false;
                //对于主视频来说，这总是正确的通道吗？
                SendMessage("{\"command\":[\"set_property\",\"vid\",1]}\n");
            }
            SendMessage("{\"command\":[\"set_property\",\"pause\",false]}\n");
        }

        public void Pause()
        {
            SendMessage("{\"command\":[\"set_property\",\"pause\",true]}\n");
        }

        //private void Stop()
        //{
        //    isVideoStopped = true;
        //    //video=no disable video but audio can still be played,
        //    //which is useful for 'play audio only' option in the future.
        //    SendMessage("{\"command\":[\"set_property\",\"vid\",\"no\"]}\n");
        //    Pause();
        //}

        public void SetVolume(int volume)
        {
            SendMessage("{\"command\":[\"set_property\",\"volume\"," + JsonConvert.SerializeObject(volume) + "]}\n");
        }

        public void SetMute(bool mute)
        {
            // 假定默认音轨为 1。
            // 我们使用静音作为 LivelyProperties 的一部分，因此改为禁用音轨。
            if (mute)
                SendMessage("{\"command\":[\"set_property\",\"aid\",\"no\"]}\n");
            else
                SendMessage("{\"command\":[\"set_property\",\"aid\",\"1\"]}\n");
        }

        public void SetPlaybackPos(float pos, PlaybackPosType type)
        {
            if (Category != WallpaperType.picture)
            {
                var posStr = JsonConvert.SerializeObject(pos);
                switch (type)
                {
                    case PlaybackPosType.absolutePercent:
                        SendMessage("{\"command\":[\"seek\"," + posStr + ",\"absolute-percent\"]}\n");
                        break;
                    case PlaybackPosType.relativePercent:
                        SendMessage("{\"command\":[\"seek\"," + posStr + ",\"relative-percent\"]}\n");
                        break;
                }
            }
        }

        private void SetLivelyProperties(string propertyPath)
        {
            try
            {
                LivelyPropertyUtil.LoadProperty(propertyPath, (control) =>
                {
                    switch (control)
                    {
                        case SliderModel sliderModel:
                            // Mpv 是强类型的；为整数命令发送小数值会失败。
                            var isFraction = (sliderModel.Step % 1) != 0;
                            SendMessage(GetMpvCommand("set_property", 
                                sliderModel.Name,
                                isFraction ? sliderModel.Value : Convert.ToInt32(sliderModel.Value)));
                            break;
                        case CheckboxModel checkbox:
                            SendMessage(GetMpvCommand("set_property", checkbox.Name, checkbox.Value));
                            break;
                        case ScalerDropdownModel scalerDropdown:
                            var scaler = (WallpaperScaler)scalerDropdown.Value;
                            UpdateScaler(scaler);
                            break;
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        public async Task ScreenCapture(string filePath)
        {
            if (Category == WallpaperType.gif)
            {
                await Task.Run(() =>
                {
                    // 读取 gif 图像的第一帧
                    using var image = new MagickImage(Model.FilePath);
                    if (image.Width < 1920)
                    {
                        // 如果图像太小，则使用整数缩放将其调整到最小 1080p 以提高清晰度。
                        image.FilterType = FilterType.Point;
                        image.Thumbnail(new Percentage(100 * 1920 / image.Width));
                    }
                    image.Write(Path.GetExtension(filePath) != ".jpg" ? filePath + ".jpg" : filePath);
                });
            }
            else
            {
                var tcs = new TaskCompletionSource();
                void LocalOutputDataReceived(object sender, DataReceivedEventArgs e)
                {
                    if (string.IsNullOrEmpty(e.Data))
                    {
                        tcs.TrySetException(new InvalidOperationException("Process exited unexpectedly."));
                    }        
                    else if (e.Data.Contains("Screenshot:"))
                    {
                        // 截图：'path'
                        var match = Regex.Match(e.Data, @"Screenshot: '([^']+)'");
                        if (match.Success && match.Groups[1].Value.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                        {
                            process.OutputDataReceived -= LocalOutputDataReceived;
                            tcs.TrySetResult();
                        }
                    }
                }
                process.OutputDataReceived += LocalOutputDataReceived;

                Logger.Info($"Mpv{uniqueId}: Taking screenshot: {filePath}");
                SendMessage(GetMpvCommand("screenshot-to-file", filePath));

                // 超时
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                using (cts.Token.Register(() => 
                {
                    if (!IsExited)
                        process.OutputDataReceived -= LocalOutputDataReceived;

                    tcs.TrySetException(new TimeoutException($"Screenshot timed out."));
                }))

                await tcs.Task;
            }
        }

        public async Task ShowAsync()
        {
            if (process is null)
                return;

            try
            {
                process.Exited += Proc_Exited;
                process.OutputDataReceived += Proc_OutputDataReceived;
                process.Start();
                Pid = process.Id;
                process.BeginOutputReadLine();

                processWaitTask = process.WaitForProcesWindow(timeOut, ctsProcessWait.Token, true);
                this.Handle = await processWaitTask;

                if (Handle.Equals(IntPtr.Zero))
                    throw new InvalidOperationException("Process window handle is null.");

                //程序已就绪！
                //TaskView 崩溃修复
                WindowUtil.BorderlessWinStyle(Handle);
                WindowUtil.RemoveWindowFromTaskbar(Handle);

                //恢复 livelyproperties.json 设置
                SetLivelyProperties(LivelyPropertyCopyPath);
                //等待片刻让属性生效。
                //Todo: 检查 ipc 消息并正确处理此问题。
                await Task.Delay(69);

                IsLoaded = true;
                Loaded?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                if (IsExited) {
                    throw GetMpvException(exitCode);
                }
                else 
                {
                    Terminate();

                    throw;
                }
            }
        }

        private void Proc_Exited(object sender, EventArgs e)
        {
            exitCode = process?.ExitCode;
            Logger.Info($"Mpv{uniqueId}: Process exited with exit code: {exitCode}");
            process.OutputDataReceived -= Proc_OutputDataReceived;
            process?.Dispose();
            IsExited = true;
            Exited?.Invoke(this, EventArgs.Empty);
        }

        private void Proc_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Logger.Info($"Mpv{uniqueId}: {e.Data}");
            }
        }

        public void Terminate()
        {
            if (IsExited)
                return;

            try
            {
                process.Kill();
            }
            catch { }
        }

        private void SendMessage(string msg)
        {
            if (IsExited)
                return;

            try
            {
                PipeClient.SendMessage(ipcServerName, msg);
            }
            catch { }
        }

        public void SendMessage(IpcMessage obj)
        {
            // TODO: 
            // 测试看看基于可用选项需要哪些 Lively 控件：https://mpv.io/manual/master/
            // 也许应该阻止某些命令？比如黑名单
            try
            {
                string msg = null;
                switch (obj.Type)
                {
                    case MessageType.lp_slider:
                        {
                            var sl = (LivelySlider)obj;
                            // Mpv 是强类型的；为整数命令发送小数值会失败。
                            var isFraction = (sl.Step % 1) != 0;
                            msg = GetMpvCommand("set_property", sl.Name, isFraction ? sl.Value : Convert.ToInt32(sl.Value));
                        }
                        break;
                    case MessageType.lp_chekbox:
                        {
                            var chk = (LivelyCheckbox)obj;
                            msg = GetMpvCommand("set_property", chk.Name, chk.Value);
                        }
                        break;
                    case MessageType.lp_button:
                        {
                            var btn = (LivelyButton)obj;
                            if (btn.IsDefault)
                            {
                                SetLivelyProperties(LivelyPropertyCopyPath);
                            }
                            else { } //未使用
                        }
                        break;
                    case MessageType.lp_dropdown:
                        //todo
                        break;
                    case MessageType.lp_textbox:
                        //todo
                        break;
                    case MessageType.lp_cpicker:
                        //todo
                        break;
                    case MessageType.lp_fdropdown:
                        //todo
                        break;
                    case MessageType.lp_dropdown_scaler:
                        {
                            var sl = (LivelyDropdownScaler)obj;
                            var scaler = (WallpaperScaler)sl.Value;
                            UpdateScaler(scaler);
                        }
                        break;
                }

                if (msg != null)
                {
                    SendMessage(msg);
                }
            }
            catch (OverflowException)
            {
                Logger.Error("Mpv{0}: Slider double -> int overlow", uniqueId); 
            }
            catch { }
        }

        public void Dispose()
        {
            // Process 对象在 Exit 事件中释放。
            Terminate();
        }

        // 参考：https://github.com/rocksdanister/lively/issues/2194
        private void UpdateScaler(WallpaperScaler scaler)
        {
            switch (scaler)
            {
                case WallpaperScaler.none:
                    SendMessage(GetMpvCommand("set_property", "keepaspect", "yes"));
                    SendMessage(GetMpvCommand("set_property", "video-unscaled", "yes"));
                    break;
                case WallpaperScaler.fill:
                    SendMessage(GetMpvCommand("set_property", "video-unscaled", "no"));
                    SendMessage(GetMpvCommand("set_property", "keepaspect", "no"));
                    break;
                case WallpaperScaler.uniform:
                    SendMessage(GetMpvCommand("set_property", "panscan", "0.0"));
                    SendMessage(GetMpvCommand("set_property", "video-unscaled", "no"));
                    SendMessage(GetMpvCommand("set_property", "keepaspect", "yes"));
                    break;
                case WallpaperScaler.uniformFill:
                    SendMessage(GetMpvCommand("set_property", "video-unscaled", "no"));
                    SendMessage(GetMpvCommand("set_property", "keepaspect", "yes"));
                    SendMessage(GetMpvCommand("set_property", "panscan", "1.0"));
                    break;
            }
        }

        #region mpv util

        /*                                      - BenchmarkDotNet -
         *|        Method     |     Mean |     Error |    StdDev |  Gen 0   | Gen 1 | Gen 2 | Allocated |
         *|------------------:|---------:|----------:|----------:|---------:|------:|------:|----------:|
         *| GetMpvCommand     | 1.493 us | 0.0085 us | 0.0080 us | 0.5741   |     - |     - |      2 KB |
         *| GetMpvCommandStrb | 1.551 us | 0.0148 us | 0.0138 us | 1.7033   |     - |     - |      5 KB |
         */

        /// <summary>
        /// 创建序列化的 mpv ipc json 字符串。
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        private static string GetMpvCommand(params object[] parameters)
        {
            var obj = new MpvCommand();
            obj.Command.AddRange(parameters);
            return JsonConvert.SerializeObject(obj) + Environment.NewLine;
        }

        /// <summary>
        /// 创建序列化的 mpv ipc json 字符串。
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        private static string GetMpvCommandStrb(params object[] parameters)
        {
            var script = new StringBuilder();
            script.Append("{\"command\":[");
            for (int i = 0; i < parameters.Length; i++)
            {
                script.Append(JsonConvert.SerializeObject(parameters[i]));
                if (i < parameters.Length - 1)
                {
                    script.Append(", ");
                }
            }
            script.Append("]}\n");
            return script.ToString();
        }

        private static string GetConfigDir()
        {
            //配置目录的优先级列表
            string[] dirs = {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins", "mpv", "portable_config"),
                Path.Combine(Constants.CommonPaths.TempVideoDir, "portable_config")
            };
            return dirs.FirstOrDefault(x => Directory.Exists(x));
        }

        // 参考：https://mpv.io/manual/master/#options-target-colorspace-hint-mode
        private static string GetMpvTargetColorSpace(TargetColorspaceHintMode color)
        {
            return color switch
            {
                TargetColorspaceHintMode.target => "target",
                TargetColorspaceHintMode.source => "source",
                TargetColorspaceHintMode.sourceDynamic => "source-dynamic",
                _ => throw new ArgumentOutOfRangeException(nameof(color), $"Unsupported color space target: {color}")
            };
        }

        // 参考：https://mpv.io/manual/master/#exit-codes
        private static Exception GetMpvException(int? exitCode)
        {
            return exitCode switch
            {
                1 => new WallpaperPluginException("Error initializing mpv. This is also returned if unknown options are passed to mpv."),
                2 or 3 => new WallpaperFileException("The file passed to mpv couldn't be played."),
                _ => new InvalidOperationException(Properties.Resources.LivelyExceptionGeneral),
            };
        }

        #endregion //mpv util
    }
}
