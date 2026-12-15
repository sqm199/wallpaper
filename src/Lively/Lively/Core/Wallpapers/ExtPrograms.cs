using Lively.Common.Extensions;
using Lively.Common.Helpers;
using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.Message;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Lively.Core.Wallpapers
{
    public class ExtPrograms : IWallpaper
    {
        public UInt32 SuspendCnt { get; set; }

        public bool IsLoaded => Handle != IntPtr.Zero;

        public WallpaperType Category => Model.LivelyInfo.Type;

        public LibraryModel Model { get; }

        public IntPtr Handle { get; private set; }

        public IntPtr InputHandle => Handle;

        public int? Pid { get; private set; } = null;

        public DisplayMonitor Screen { get; set; }

        public string LivelyPropertyCopyPath => null;

        public bool IsExited { get; private set; }

        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly CancellationTokenSource ctsProcessWait = new CancellationTokenSource();
        private Task<IntPtr> processWaitTask;
        private readonly Process process;
        private static int globalCount;
        private readonly int uniqueId;
        private readonly int timeOut;

        public event EventHandler Exited;
        public event EventHandler Loaded;

        /// <summary>
        /// 启动程序(.exe)，如 Unity、godot.. 作为壁纸。
        /// </summary>
        /// <param name="path">程序 exe 路径</param>
        /// <param name="model">壁纸数据</param>
        /// <param name="display">屏幕元数据</param>
        /// <param name="timeOut">等待程序就绪的时间（毫秒）</param>
        public ExtPrograms(string path, LibraryModel model, DisplayMonitor display, int timeOut = 20000)
        {
            // Unity 标志
            //-popupwindow 从任务栏中移除
            //-fullscreen 禁用编译时设置的全屏模式（Lively 改为处理窗口大小调整）。
            //替代标志：
            //Unity 会自动附加到 workerw；问题：进程窗口句柄返回零。
            //Examples: "-parentHWND " + workerw.ToString();// + " -popupwindow" + " -;
            //"-popupwindow -screen-fullscreen 0";
            this.process = new Process()
            {
                EnableRaisingEvents = true,
                StartInfo = new()
                {
                    FileName = path,
                    UseShellExecute = false,
                    WorkingDirectory = System.IO.Path.GetDirectoryName(path),
                    Arguments = model.LivelyInfo.Arguments,
                }
            };
            this.Model = model;
            this.Screen = display;
            this.timeOut = timeOut;
            SuspendCnt = 0;

            //用于日志记录
            uniqueId = globalCount++;
        }

        public async void Close()
        {
            if (IsExited)
                return;

            ctsProcessWait.TaskWaitCancel();
            while(!processWaitTask.IsTaskWaitCompleted())
                await Task.Delay(1);

            //不可靠，应用可能拒绝关闭（打开对话框窗口等）
            //Proc.CloseMainWindow();
            Terminate();
        }

        public void Pause()
        {
            if (process != null)
            {
                //方法 0，问题：并非对所有程序都有效
                //NativeMethods.DebugActiveProcess((uint)Proc.Id);

                //方法 1，问题：恢复会耗时？！
                //NativeMethods.NtSuspendProcess(Proc.Handle);

                //方法 2，问题：死锁/线程问题
                /*
                try
                {
                    ProcessSuspend.SuspendAllThreads(this);
                    //thread buggy noise otherwise?!
                    VolumeMixer.SetApplicationMute(Proc.Id, true);
                }
                catch { }
                */
            }
        }

        public void Play()
        {
            if (process != null)
            {
                //方法 0，问题：并非对所有程序都有效
                //NativeMethods.DebugActiveProcessStop((uint)Proc.Id);

                //方法 1，问题：恢复会耗时？！
                //NativeMethods.NtResumeProcess(Proc.Handle);

                //方法 2，问题：死锁/线程问题
                /*
                try
                {
                    ProcessSuspend.ResumeAllThreads(this);
                    //thread buggy noise otherwise?!
                    VolumeMixer.SetApplicationMute(Proc.Id, false);
                }
                catch { }
                */
            }
        }

        public async Task ShowAsync()
        {
            if (process is null)
                return;

            try
            {
                process.Exited += Proc_Exited;
                process.Start();
                Pid = process.Id;
                processWaitTask = process.WaitForProcessOrGameWindow(Category, timeOut, ctsProcessWait.Token, true);
                this.Handle = await processWaitTask;
                if (Handle.Equals(IntPtr.Zero))
                {
                    throw new InvalidOperationException(Properties.Resources.LivelyExceptionGeneral);
                }
                else
                {
                    //程序已就绪！
                    //TaskView 崩溃修复
                    WindowUtil.BorderlessWinStyle(Handle);
                    WindowUtil.RemoveWindowFromTaskbar(Handle);
                }
                Loaded?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                Terminate();

                throw;
            }
        }

        private void Proc_Exited(object sender, EventArgs e)
        {
            Logger.Info($"Program{uniqueId}: Process exited with exit code: {process?.ExitCode}");
            process?.Dispose();
            IsExited = true;
            Exited?.Invoke(this, EventArgs.Empty);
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

        public void SetVolume(int volume)
        {
            try
            {
                VolumeMixerUtil.SetApplicationVolume(process.Id, volume);
            }
            catch { }
        }

        public void SetMute(bool mute)
        {
            //待办
        }

        public void SetPlaybackPos(float pos, PlaybackPosType type)
        {
            //待办
        }

        public Task ScreenCapture(string filePath)
        {
            throw new NotImplementedException();
        }

        public void SendMessage(IpcMessage obj)
        {
            //待办
        }

        public void Dispose()
        {
            // Process 对象在 Exit 事件中释放。
            Terminate();
        }
    }
}
