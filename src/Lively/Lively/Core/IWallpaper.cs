using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.Message;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Lively.Core
{
    public interface IWallpaper : IDisposable
    {
        /// <summary>
        /// 壁纸退出事件已触发
        /// </summary>
        bool IsExited { get; }
        /// <summary>
        /// 壁纸加载完成状态（包括 LivelyProperties 恢复。）
        /// </summary>
        /// <returns></returns>
        bool IsLoaded { get; }
        /// <summary>
        /// 获取 lively 壁纸类型。
        /// </summary>
        /// <returns></returns>
        WallpaperType Category { get; }
        /// <summary>
        /// 获取壁纸元数据。
        /// </summary>
        /// <returns></returns>
        LibraryModel Model { get; }
        /// <summary>
        /// 获取窗口句柄。
        /// </summary>
        /// <returns></returns>
        IntPtr Handle { get; }
        /// <summary>
        /// 获取输入窗口的句柄。
        /// </summary>
        /// <returns></returns>
        IntPtr InputHandle { get; }
        /// <summary>
        /// 进程 Id。
        /// </summary>
        /// <returns>如果不是程序类型壁纸则返回 null。</returns>
        int? Pid { get; }
        /// <summary>
        /// 启动壁纸。
        /// </summary>
        Task ShowAsync();
        /// <summary>
        /// 暂停壁纸播放。
        /// </summary>
        void Pause();
        /// <summary>
        /// 启动/恢复壁纸播放。
        /// </summary>
        void Play();
        /// <summary>
        /// 正常关闭壁纸。
        /// </summary>
        void Close();
        /// <summary>
        /// 立即终止壁纸。
        /// 仅对程序类型壁纸有效，否则与 Close() 相同。
        /// </summary>
        void Terminate();
        /// <summary>
        /// 获取壁纸当前运行的显示设备。
        /// </summary>
        /// <returns></returns>
        DisplayMonitor Screen { get; set; }
        /// <summary>
        /// 向程序类型壁纸发送 ipc 消息。
        /// </summary>
        /// <param name="msg"></param>
        void SendMessage(IpcMessage obj);
        /// <summary>
        /// 获取 Savedata/wpdata 中 LivelyProperties.json 副本文件的位置。
        /// 这是原始文件的副本（不同屏幕将拥有不同的副本。）
        /// </summary>
        /// <returns>如果没有文件则返回 null。</returns>
        string LivelyPropertyCopyPath { get; }
        /// <summary>
        /// 设置壁纸音量。
        /// </summary>
        /// <param name="volume">范围 0 - 100</param>
        void SetVolume(int volume);
        /// <summary>
        /// 静音/禁用音轨。
        /// </summary>
        /// <param name="mute">true：静音</param>
        void SetMute(bool mute);
        /// <summary>
        /// 设置壁纸在时间轴中的位置。 <br>
        /// 对于非视频壁纸，只有值 0 有效。</br>
        /// </summary>
        /// <param name="pos">范围 0 - 100</param>
        void SetPlaybackPos(float pos, PlaybackPosType type);
        /// <summary>
        /// 捕获壁纸视图并保存为图像（.jpg）
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        Task ScreenCapture(string filePath);

        public event EventHandler Exited;
        public event EventHandler Loaded;
    }

    public enum PlaybackPosType
    {
        absolutePercent, 
        relativePercent
    }
}
