namespace Lively.Core.Watchdog
{
    /// <summary>
    /// 在发生故障时监控并关闭壁纸插件的外部服务。
    /// </summary>
    public interface IWatchdogService
    {
        public bool IsRunning { get; }
        /// <summary>
        /// 添加要监控的程序。
        /// </summary>
        /// <param name="pid">程序的进程 ID。</param>
        void Add(int pid);
        /// <summary>
        /// 清除当前正在监控的程序。
        /// </summary>
        void Clear();
        /// <summary>
        /// 移除对指定程序的监控。
        /// </summary>
        /// <param name="pid">程序的进程 ID。</param>
        void Remove(int pid);
        /// <summary>
        /// 启动看门狗服务。
        /// </summary>
        void Start();
    }
}