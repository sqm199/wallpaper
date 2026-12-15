using System;

namespace Lively.Models.Services
{
    public class HardwareUsageEventArgs : EventArgs
    {
        /// <summary>
        /// 主 CPU 名称。
        /// </summary>
        public string NameCpu { get; set; }
        /// <summary>
        /// 主 GPU 名称。
        /// </summary>
        public string NameGpu { get; set; }
        /// <summary>
        /// 与任务管理器类似的 CPU 使用率百分比（处理器时间）。
        /// </summary>
        public string NameNetCard { get; set; }
        /// <summary>
        /// 当前 CPU 总使用率百分比。
        /// </summary>
        public float CurrentCpu { get; set; }
        /// <summary>
        /// 与任务管理器类似的 GPU 使用率百分比（GPU 3D 引擎）。
        /// </summary>
        public float CurrentGpu3D { get; set; }
        /// <summary>
        /// 空闲内存，单位为兆字节。
        /// </summary>
        public float CurrentRamAvail { get; set; }
        /// <summary>
        /// 网络下载速度（字节/秒）
        /// </summary>
        public float CurrentNetDown { get; set; }
        /// <summary>
        /// 网络上传速度（字节/秒）
        /// </summary>
        public float CurrentNetUp { get; set; }
        /// <summary>
        /// 系统总内存大小（兆字节）
        /// </summary>
        public long TotalRam { get; set; }
    }
}
