using Lively.Common.Services;
using Microsoft.UI.Dispatching;
using System;

namespace Lively.UI.WinUI.Services
{
    public class DispatcherService : IDispatcherService
    {
        private readonly DispatcherQueue dispatcherQueue;

        public DispatcherService()
        {
            // MainWindow 调度器可能尚未就绪，因此改为创建我们自己的调度器。
            dispatcherQueue = DispatcherQueue.GetForCurrentThread() ?? DispatcherQueueController.CreateOnCurrentThread().DispatcherQueue;
        }

        public bool TryEnqueue(Action action)
        {
            return dispatcherQueue.TryEnqueue(() => action());
        }
    }
}
