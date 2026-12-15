using CommandLine;
using LibVLCSharp.Shared;
using Lively.Common.Extensions;
using Lively.Common.Helpers;
using Lively.Common.JsonConverters;
using Lively.Models.Enums;
using Lively.Models.Message;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lively.Player.Vlc
{
    public partial class Form1 : Form
    {
        private LibVLC libVLC;
        private StartArgs startArgs;
        private MediaPlayer mediaPlayer;
        private Media media;

        private WallpaperScaler CurrentScaler { get; set; } = WallpaperScaler.uniform;
        private bool IsDebugging { get; } = BuildInfoUtil.IsDebugBuild();

        public Form1()
        {
            InitializeComponent();
            if (IsDebugging)
            {
                startArgs = new StartArgs()
                {
                    FilePath = "",
                    Properties = "",
                    Volume = 100,
                    HardwareDecoding = true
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
                    AppTheme.Auto => ThemeUtil.GetWindowsTheme() == AppTheme.Dark ? darkColor : lightColor,
                    AppTheme.Light => lightColor,
                    AppTheme.Dark => darkColor,
                    _ => darkColor,
                };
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

        private void Form1_Load(object sender, EventArgs e)
        {
            // 我们在 Shown() 中初始化 Vlc 以避免阻塞。
        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            SendToParent(new LivelyMessageHwnd() {
                Hwnd = this.Handle.ToInt32()
            });

            try
            {
                await InitializeVlc();

                media = new Media(libVLC, startArgs.FilePath, FromType.FromPath);
                mediaPlayer.Play(media);

                await RestoreLivelyProperties(startArgs.Properties);
                SendToParent(new LivelyMessageWallpaperLoaded() { Success = true });
            }
            catch (Exception ex)
            {
                ex.SendError(SendToParent, "Failed to initialize player");
                // 退出或显示自定义错误页面。
                Environment.Exit(1);
            }
            finally
            {
                _ = ListenToParent();
            }
        }

        private async Task InitializeVlc()
        {
            // 阻塞操作，留出时间让加载 picturebox 可见。
            await Task.Delay(100);
            Core.Initialize();

            // "--no-disable-screensaver" : 启用显示器休眠。
            // "--no-stats" : 禁用本地收集统计信息。
            // 参考：https://wiki.videolan.org/VLC_command-line_help
            libVLC = new LibVLC("no-disable-screensaver",
                "no-stats",
                "no-osd",
                "no-spu",
                "no-sub-autodetect-file",
                "no-snapshot-preview");
            mediaPlayer = new MediaPlayer(libVLC)
            {
                Volume = startArgs.Volume,
                EnableHardwareDecoding = startArgs.HardwareDecoding,
                EnableKeyInput = false,
                EnableMouseInput = false
            };
            mediaPlayer.EndReached += MediaPlayer_EndReached;
            mediaPlayer.EncounteredError += MediaPlayer_EncounteredError;
            videoView1.MediaPlayer = mediaPlayer;
            pictureBox1.Visible = false;
            videoView1.Visible = true;
            EnableImageOptions(true);
            SetScale(CurrentScaler);
        }

        private void MediaPlayer_EndReached(object sender, EventArgs e)
        {
            // --loop, --inpur-repeat 不起作用。
            // 或者可以在达到阈值后重置位置。
            ThreadPool.QueueUserWorkItem(_ => mediaPlayer.Play(media));
        }

        private void MediaPlayer_EncounteredError(object sender, EventArgs e)
        {
            "MediaPlayer_EncounteredError".SendError(SendToParent);
        }

        public void Play() => mediaPlayer.Play();

        public void Pause() => mediaPlayer.SetPause(true);

        public bool IsPlaying() => mediaPlayer.IsPlaying;

        public void SetVolume(int volume) => mediaPlayer.Volume = volume;

        private void SetPlaybackSpeed(float speed)
        {
            mediaPlayer.SetRate(speed);
        }

        private void SetMute(bool mute)
        {
            mediaPlayer.Mute = mute;
        }

        private void EnableImageOptions(bool isEnable)
        {
            if (!mediaPlayer.EnableHardwareDecoding) {
                "Hardware decoding is disabled, filters turned off for stability.".SendLog(SendToParent);
                return;
            }

            mediaPlayer.SetAdjustInt(VideoAdjustOption.Enable, isEnable ? 1 : 0);
        }

        private void SetImageOption(VideoAdjustOption option, float value)
        {
            // 禁用后处理时会崩溃。
            if (!mediaPlayer.EnableHardwareDecoding)
                return;

            mediaPlayer.SetAdjustFloat(option, value);
        }

        public bool CaptureScreenshot(string filePath)
        {
            try
            {
                // 问题：纯绿色图像。
                // 问题：无法移除缩略图。
                // 参考：https://forum.videolan.org/viewtopic.php?f=14&t=144069&p=546844
                // https://forum.videolan.org/viewtopic.php?f=32&t=146793
                EnableImageOptions(false);
                return mediaPlayer.TakeSnapshot(0, filePath, 0, 0);
            }
            finally
            {
                EnableImageOptions(true);
            }
        }

        private string GetAspectRatio()
        {
            return this.videoView1.Width > 0 && this.videoView1.Height > 0 ? $"{this.videoView1.Width}:{this.videoView1.Height}" : null;
        }

        private void SetScale(WallpaperScaler scaler)
        {
            if (mediaPlayer == null)
                return;

            switch (scaler)
            {
                case WallpaperScaler.none:
                    // 原始大小，不缩放
                    mediaPlayer.Scale = 1.0f;
                    mediaPlayer.AspectRatio = null;
                    mediaPlayer.CropGeometry = null;
                    break;
                case WallpaperScaler.fill:
                    // 拉伸以填充窗口（可能变形）
                    mediaPlayer.Scale = 0f;           // 自动缩放到窗口
                    mediaPlayer.AspectRatio = GetAspectRatio();
                    mediaPlayer.CropGeometry = null;
                    break;
                case WallpaperScaler.uniformFill:
                    // 保持宽高比填充窗口（裁剪两侧）
                    mediaPlayer.Scale = 0f;           // 自动缩放到窗口
                    mediaPlayer.AspectRatio = null;   // 保持原始宽高比  
                    mediaPlayer.CropGeometry = GetAspectRatio(); // 裁剪为窗口比例
                    break;
                case WallpaperScaler.uniform:
                case WallpaperScaler.auto:
                    // 保持宽高比适应窗口内部（加黑边）
                    mediaPlayer.Scale = 0f;           // 自动缩放到窗口
                    mediaPlayer.AspectRatio = null;   // 保持原始宽高比
                    mediaPlayer.CropGeometry = null;  // 不裁剪
                    break;
            }
            CurrentScaler = scaler;
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            SetScale(CurrentScaler);
        }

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
                            // 当重定向流关闭时，会向事件处理程序发送一个 null 行。 
                            break;
                        }
                        else
                        {
                            try
                            {
                                var close = false;
                                var obj = JsonConvert.DeserializeObject<IpcMessage>(text, new JsonSerializerSettings() { Converters = { new IpcMessageConverter() } });
                                this.Invoke((Action)(async () =>
                                {
                                    switch (obj.Type)
                                    {
                                        case MessageType.cmd_reload:
                                            mediaPlayer.Position = 0f;
                                            break;
                                        case MessageType.cmd_screenshot:
                                            var scr = (LivelyScreenshotCmd)obj;
                                            var success = CaptureScreenshot(scr.FilePath);
                                            SendToParent(new LivelyMessageScreenshot() {
                                                FileName = Path.GetFileName(scr.FilePath),
                                                Success = success
                                            });
                                            break;
                                        case MessageType.lp_slider:
                                            var sl = (LivelySlider)obj;
                                            SetLivelyProperty(sl.Name, sl.Value);
                                            break;
                                        case MessageType.lp_chekbox:
                                            var cb = (LivelyCheckbox)obj;
                                            SetLivelyProperty(cb.Name, cb.Value);
                                            break;
                                        case MessageType.lp_dropdown_scaler:
                                            var dds = (LivelyDropdownScaler)obj;
                                            SetLivelyProperty(dds.Name, dds.Value);
                                            break;
                                        case MessageType.cmd_suspend:
                                            Pause();
                                            break;
                                        case MessageType.cmd_resume:
                                            Play();
                                            break;
                                        case MessageType.cmd_close:
                                            close = true;
                                            break;
                                        case MessageType.cmd_volume:
                                            var vc = (LivelyVolumeCmd)obj;
                                            SetVolume(vc.Volume);
                                            break;
                                        case MessageType.lp_button:
                                            var btn = (LivelyButton)obj;
                                            if (btn.IsDefault)
                                                await RestoreLivelyProperties(startArgs.Properties);
                                            break;
                                    }
                                }));

                                if (close)
                                    break;
                            }
                            catch (Exception ie)
                            {
                                ie.SendError(SendToParent);
                            }
                        }
                    }
                });
            }
            catch (Exception e)
            {
                e.SendError(SendToParent);
            }
            finally
            {
                this.Invoke((Action)Application.Exit);
            }
        }

        private async Task RestoreLivelyProperties(string propertyPath)
        {
            try
            {
                // 禁用视频调整滤镜，以防止批量更新属性期间状态损坏。
                EnableImageOptions(false);
                await LivelyPropertyUtil.LoadProperty(propertyPath, Path.GetDirectoryName(startArgs.FilePath), async (key, value) =>
                {
                    SetLivelyProperty(key, value);
                });
            }
            catch (Exception ex)
            {
                ex.SendError(SendToParent);
            }
            finally
            {
                // 所有属性设置完成后重新启用滤镜。
                EnableImageOptions(true);
            }
        }

        private void SetLivelyProperty(string key, object value)
        {
            // 图像属性滤镜（调整）
            // --contrast =< float[0.000000..2.000000] >
            //                           图像对比度(0 - 2)
            //     设置图像对比度，范围 0 到 2。默认为 1。
            // --brightness =< float[0.000000..2.000000] >
            //                            图像亮度(0 - 2)
            //     设置图像亮度，范围 0 到 2。默认为 1。
            // --hue =< float[-180.000000..180.000000] >
            //                            图像色相(-180..180)
            //     设置图像色相，范围 -180 到 180。默认为 0。
            // --saturation =< float[0.000000..3.000000] >
            //                            图像饱和度(0 - 3)
            //     设置图像饱和度，范围 0 到 3。默认为 1。
            // --gamma =< float[0.010000..10.000000] >
            //                            图像伽马(0 - 10)
            //     设置图像伽马，范围 0.01 到 10。默认为 1。
            // 参考：https://wiki.videolan.org/VLC_command-line_help

            switch (key.ToLower())
            {
                case "saturation":
                    {
                        float inputValue = Convert.ToSingle(value);
                        // 将 -100..100 映射到 VLC 范围 0.0..3.0（默认 1.0）
                        float saturation = MapWithPivot(inputValue, -100f, 100f, 0f, 0f, 3f, 1f);
                        SetImageOption(VideoAdjustOption.Saturation, saturation);
                    }
                    break;
                case "brightness":
                    {
                        float inputValue = Convert.ToSingle(value);
                        // 将 -100..100 映射到 VLC 范围 0.0..2.0（默认 1.0）
                        float brightness = MapWithPivot(inputValue, -100f, 100f, 0f, 0f, 2f, 1f);
                        SetImageOption(VideoAdjustOption.Brightness, brightness);
                    }
                    break;
                case "contrast":
                    {
                        float inputValue = Convert.ToSingle(value);
                        // 将 -100..100 映射到 VLC 范围 0.0..2.0（默认 1.0）
                        float contrast = MapWithPivot(inputValue, -100f, 100f, 0f, 0f, 2f, 1f);
                        SetImageOption(VideoAdjustOption.Contrast, contrast);
                    }
                    break;
                case "hue":
                    {
                        float inputValue = Convert.ToSingle(value);
                        // 将 -100..100 映射到 VLC 范围 -180..180（默认 0）
                        float hue = MapWithPivot(inputValue, -100f, 100f, 0f, -180f, 180f, 0f);
                        SetImageOption(VideoAdjustOption.Hue, hue);
                    }
                    break;
                // 此滤镜不起作用？
                //case "gamma":
                //    {
                //        float inputValue = Convert.ToSingle(value);
                //        // Map -100..100 to VLC range 0.01..10.0 (default 1.0)
                //        float gamma = MapWithPivot(inputValue, -100f, 100f, 0f, 0.01f, 10f, 1f);
                //        SetImageOption(VideoAdjustOption.Gamma, gamma);
                //    }
                //    break;
                case "speed":
                    {
                        float inputValue = Convert.ToSingle(value);
                        // 速度已在正确范围内（0.25 - 5.0）。
                        //  --rate=<float [-340282346638528859811704183484516925440.000000 .. 340282346638528859811704183484516925440.000000]>
                        SetPlaybackSpeed(inputValue);
                    }
                    break;
                case "scaler":
                    {
                        var newScale = (WallpaperScaler)value;
                        SetScale(newScale);
                    }
                    break;
                case "mute":
                    {
                        SetMute((bool)value);
                    }
                    break;
                default:
                    $"Unknown livelyproperty: {key}".SendLog(SendToParent);
                    break;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            mediaPlayer?.Stop();
            mediaPlayer?.Dispose();
            libVLC?.Dispose();
            media?.Dispose();
        }

        private void SendToParent(IpcMessage obj)
        {
            if (!IsDebugging)
                Console.WriteLine(JsonConvert.SerializeObject(obj));

            Debug.WriteLine(JsonConvert.SerializeObject(obj));
        }

        float MapWithPivot(
            float value,
            float sourceMin, 
            float sourceMax,
            float sourcePivot, 
            float targetMin, 
            float targetMax,
            float targetPivot)
        {
            // 限制范围以避免外推
            if (value < sourceMin) 
                value = sourceMin;
            else if (value > sourceMax) 
                value = sourceMax;

            if (value >= sourcePivot)
            {
                // 上半部分
                return targetPivot + (value - sourcePivot) /
                       (sourceMax - sourcePivot) * (targetMax - targetPivot);
            }
            else
            {
                // 下半部分
                return targetPivot + (value - sourcePivot) /
                       (sourceMin - sourcePivot) * (targetMin - targetPivot);
            }
        }
    }
}
