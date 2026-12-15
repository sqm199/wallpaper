using CefSharp;
using CefSharp.Callback;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Lively.Player.CefSharp.Extensions.CefSharp.DevTools
{
    /// <summary>
    /// 用于捕获 DevTools 方法的响应
    /// （不处理 DevTools 事件）
    /// </summary>
    public class TaskMethodDevToolsMessageObserver : IDevToolsMessageObserver
    {
        private readonly TaskCompletionSource<Tuple<bool, byte[]>> taskCompletionSource = new TaskCompletionSource<Tuple<bool, byte[]>>(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly int matchMessageId;

        public TaskMethodDevToolsMessageObserver(int messageId)
        {
            matchMessageId = messageId;
        }

        void IDisposable.Dispose()
        {

        }

        void IDevToolsMessageObserver.OnDevToolsAgentAttached(IBrowser browser)
        {

        }

        void IDevToolsMessageObserver.OnDevToolsAgentDetached(IBrowser browser)
        {

        }

        void IDevToolsMessageObserver.OnDevToolsEvent(IBrowser browser, string method, Stream parameters)
        {

        }

        bool IDevToolsMessageObserver.OnDevToolsMessage(IBrowser browser, Stream message)
        {
            return false;
        }

        void IDevToolsMessageObserver.OnDevToolsMethodResult(IBrowser browser, int messageId, bool success, Stream result)
        {
            //我们找到了要查找的消息 Id
            if (matchMessageId == messageId)
            {
                var memoryStream = new MemoryStream((int)result.Length);

                result.CopyTo(memoryStream);

                var response = Tuple.Create(success, memoryStream.ToArray());

                taskCompletionSource.TrySetResult(response);
            }
        }

        public Task<Tuple<bool, byte[]>> Task
        {
            get { return taskCompletionSource.Task; }
        }
    }
}
