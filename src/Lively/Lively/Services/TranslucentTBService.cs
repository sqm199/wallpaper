using ImageMagick;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.Services;
using Lively.Models.Enums;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace Lively.Services
{
    //参考：
    //https://gist.github.com/riverar/fd6525579d6bbafc6e48
    public class TranslucentTBService : ITransparentTbService
    {
        public bool IsRunning { get; private set; } = false;
        private Color accentColor = Color.FromArgb(0, 0, 0);
        private TaskbarTheme taskbarTheme = TaskbarTheme.none;
        private AccentPolicy accentPolicyRegular = new AccentPolicy();
        private bool disposedValue;

        private readonly bool incompatibleProgramFound;
        private readonly System.Timers.Timer _timer = new System.Timers.Timer();
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly static IDictionary<string, string> incompatiblePrograms = new Dictionary<string, string>() {
            {"TranslucentTB", "344635E9-9AE4-4E60-B128-D53E25AB70A7"},
            {"TaskbarX", null}, //没有 mutex
        };

        public TranslucentTBService()
        {
            string pgm = null;
            if ((pgm = CheckIncompatiblePrograms()) != null)
            {
                Logger.Info($"TranluscentTaskbar disabled, incompatible program found: {pgm}");
                incompatibleProgramFound = true;
            }
            _timer.Interval = 500;
            _timer.Elapsed += (_, _) =>
            {
                SetTaskbarTransparent(taskbarTheme);
            };

            SystemEvents.SessionSwitch += (s, e) => {
                if (e.Reason == SessionSwitchReason.SessionUnlock && IsRunning)
                {
                    ResetTaskbar();
                }
            };
        }

        public void Start(TaskbarTheme theme)
        {
            if (incompatibleProgramFound || !IsSupportedWindows11)
                return;

            if (theme == TaskbarTheme.none)
            {
                Stop();
            }
            else
            {
                _timer.Stop();
                SetTheme(theme);
                ResetTaskbar();
                _timer.Start();
                IsRunning = true;
                Logger.Info("Taskbar theme service started.");
            }
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            _timer.Stop();
            ResetTaskbar();
            IsRunning = false;
            Logger.Info("Taskbar theme service stopped.");
        }

        private void SetTheme(TaskbarTheme theme)
        {
            taskbarTheme = theme;
            Logger.Info("Taskbar theme: {0}", theme);
            switch (taskbarTheme)
            {
                case TaskbarTheme.none:
                    //accent.AccentState = AccentState.ACCENT_DISABLED;
                    break;
                case TaskbarTheme.clear:
                    accentPolicyRegular.GradientColor = 16777215; //00FFFFFF
                    accentPolicyRegular.AccentState = AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT;
                    break;
                case TaskbarTheme.blur:
                    accentPolicyRegular.GradientColor = 0;
                    accentPolicyRegular.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;
                    break;
                case TaskbarTheme.color:
                    //待办
                    break;
                case TaskbarTheme.fluent:
                    accentPolicyRegular.GradientColor = 167772160; //A000000
                    accentPolicyRegular.AccentState = AccentState.ACCENT_ENABLE_FLUENT;
                    break;
                case TaskbarTheme.wallpaper:
                    accentPolicyRegular.GradientColor = Convert.ToUInt32(string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", 200, accentColor.B, accentColor.G, accentColor.R), 16);
                    accentPolicyRegular.AccentState = AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT;
                    break;
                case TaskbarTheme.wallpaperFluent:
                    accentPolicyRegular.GradientColor = Convert.ToUInt32(string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", 125, accentColor.B, accentColor.G, accentColor.R), 16);
                    accentPolicyRegular.AccentState = AccentState.ACCENT_ENABLE_FLUENT;
                    break;
            }
        }

        public void SetAccentColor(Color color)
        {
            accentColor = color;
            Start(taskbarTheme);
        }

        private void SetTaskbarTransparent(TaskbarTheme theme)
        {
            if (theme == TaskbarTheme.none)
            {
                return;
            }

            var taskbars = GetTaskbars();
            if (taskbars.Count != 0)
            {
                var accentPtr = IntPtr.Zero;
                try
                {
                    var accentStructSize = Marshal.SizeOf(accentPolicyRegular);
                    accentPtr = Marshal.AllocHGlobal(accentStructSize);
                    Marshal.StructureToPtr(accentPolicyRegular, accentPtr, false);
                    var data = new WindowCompositionAttributeData
                    {
                        Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY,
                        SizeOfData = accentStructSize,
                        Data = accentPtr
                    };

                    foreach (var taskbar in taskbars)
                    {
                        SetWindowCompositionAttribute(taskbar, ref data);
                    }
                }
                catch (Exception e)
                {
                    Logger.Error(e.ToString());
                    Stop();
                }
                finally
                {
                    //此结构不需要..
                    //Marshal.DestroyStructure(accentPtr, typeof(AccentPolicy));
                    Marshal.FreeHGlobal(accentPtr);
                }
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    Stop();
                }

                // TODO: 释放非托管资源（非托管对象）并重写终结器
                // TODO: 将大型字段设置为 null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~TransparentTbService()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // 请勿修改此代码。将清理代码放入 'Dispose(bool disposing)' 方法中
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #region helpers

        private List<IntPtr> GetTaskbars()
        {
            IntPtr taskbar;
            var taskbars = new List<IntPtr>(2);
            //主任务栏..
            if ((taskbar = NativeMethods.FindWindow("Shell_TrayWnd", null)) != IntPtr.Zero)
            {
                taskbars.Add(taskbar);
            }
            //副任务栏..
            if ((taskbar = NativeMethods.FindWindow("Shell_SecondaryTrayWnd", null)) != IntPtr.Zero)
            {
                taskbars.Add(taskbar);
                while ((taskbar = NativeMethods.FindWindowEx(IntPtr.Zero, taskbar, "Shell_SecondaryTrayWnd", IntPtr.Zero)) != IntPtr.Zero)
                {
                    taskbars.Add(taskbar);
                }
            }
            return taskbars;
        }

        private void ResetTaskbar()
        {
            if (incompatibleProgramFound || !IsSupportedWindows11)
                return;

            foreach (var taskbar in GetTaskbars())
            {
                NativeMethods.SendMessage(taskbar, (int)NativeMethods.WM.DWMCOMPOSITIONCHANGED, IntPtr.Zero, IntPtr.Zero);
            }
        }

        public string CheckIncompatiblePrograms()
        {
            foreach (var item in incompatiblePrograms)
            {
                if (item.Value != null)
                {
                    try
                    {
                        Mutex mutex = null;
                        try
                        {
                            if (Mutex.TryOpenExisting(item.Value, out mutex))
                            {
                                return item.Key;
                            }
                        }
                        finally
                        {
                            mutex?.Dispose();
                        }
                    }
                    catch { } //跳过
                }
                else
                {
                    try
                    {
                        var proc = Process.GetProcessesByName(item.Key);
                        if (proc.Count() != 0)
                        {
                            return item.Key;
                        }
                    }
                    catch { } //跳过
                }
            }
            return null;
        }

        /// <summary>
        /// 快速计算图像文件的平均颜色。
        /// </summary>
        /// <param name="imgPath">图像文件路径。</param>
        /// <returns></returns>
        public Color GetAverageColor(string imgPath)
        {
            //通过缩放到 1x1 计算颜色平均值..
            using var image = new MagickImage(imgPath);
            //与使用盒式滤波缩放相同，Sample(1,1) 虽然更快但不可靠..
            image.Scale(1, 1);

            //获取新像素..
            using var pixels = image.GetPixels();
            var color = pixels.GetPixel(0, 0).ToColor();

            //ImageMagick Q16 颜色范围为 0 - 65535。
            //ImageMagick Q8 颜色范围为 0 - 255。
            return Color.FromArgb(255 * color.R / 255, 255 * color.G / 255, 255 * color.B / 255);
        }

        private static bool IsSupportedWindows11 => Environment.OSVersion.Version < new Version(10, 0, 22621, 1343);

        #endregion //辅助方法

        #region pinvoke {undocumented}

        [DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttribute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        internal enum WindowCompositionAttribute
        {
            // ...
            WCA_ACCENT_POLICY = 19
            // ...
        }

        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_ENABLE_FLUENT = 4 //不喜欢 alpha = 0
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public int AccentFlags;
            public uint GradientColor; //AABBGGRR
            public int AnimationId;
        }

        #endregion //pinvoke {undocumented}
    }
}
