using CefSharp;
using Lively.Models.Message;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lively.Player.CefSharp.Extensions.CefSharp.DevTools
{
    public static partial class DevToolsExtensions
    {

        private static int LastMessageId = 600000;
        /// <summary>
        /// 调用 Page.captureScreenshot，不传入任何可选参数
        /// （结果为默认视口的 PNG 图像）
        /// https://chromedevtools.github.io/devtools-protocol/tot/Page/#method-captureScreenshot
        /// </summary>
        /// <param name="browser">ChromiumWebBrowser 实例</param>
        /// <returns>PNG 编码的图像，以 byte[] 表示</returns>
        public static async Task<byte[]> CaptureScreenshot(this IWebBrowser chromiumWebBrowser, ScreenshotFormat format)
        {
            if (chromiumWebBrowser is null)
                return null;

            //if (!browser.HasDocument)
            //{
            //    throw new System.Exception("Page hasn't loaded");
            //}

            var host = chromiumWebBrowser.GetBrowserHost();

            if (host == null || host.IsDisposed)
            {
                throw new Exception("BrowserHost is Null or Disposed");
            }

            //var param = new Dictionary<string, object>
            //{
            //    { "format", "png" },
            //}

            var msgId = Interlocked.Increment(ref LastMessageId);

            var observer = new TaskMethodDevToolsMessageObserver(msgId);

            //确保完成后释放观察者注册
            //TODO: 创建一个将任务映射到 Id 的单一观察者
            //或者至少为每种类型、事件和方法各创建一个
            using (var observerRegistration = host.AddDevToolsMessageObserver(observer))
            {
                //Page.captureScreenshot 默认使用 PNG，所有参数均为可选
                //对于此 DevTools 方法
                int id = 0;
                const string methodName = "Page.captureScreenshot";
                Dictionary<string, object> param = null;
                switch (format)
                {
                    case ScreenshotFormat.jpeg:
                        param = new Dictionary<string, object> { { "format", "jpeg" } };
                        break;
                    case ScreenshotFormat.png:
                        param = null; // 默认
                        break;
                    case ScreenshotFormat.webp:
                        param = new Dictionary<string, object> { { "format", "webp" } };
                        break;
                    case ScreenshotFormat.bmp:
                        // CEF 不支持
                        param = null; // 默认
                        break;
                }

                //TODO: 简化此处，我们可以使用 Func 来减少代码重复
                if (Cef.CurrentlyOnThread(CefThreadIds.TID_UI))
                {
                    id = host.ExecuteDevToolsMethod(msgId, methodName, param);
                }
                else
                {
                    id = await Cef.UIThreadTaskFactory.StartNew(() =>
                    {
                        return host.ExecuteDevToolsMethod(msgId, methodName, param);
                    });
                }

                if (id != msgId)
                {
                    throw new Exception("Message Id doesn't match the provided Id");
                }

                var result = await observer.Task;

                var success = result.Item1;

                dynamic response = JsonConvert.DeserializeObject<dynamic>(Encoding.UTF8.GetString(result.Item2));

                //成功
                if (success)
                {
                    return Convert.FromBase64String((string)response.data);
                }

                var code = (string)response.code;
                var message = (string)response.message;

                throw new Exception(code + ":" + message);
            }
        }

        public static async Task CaptureScreenshot(this IWebBrowser chromeBrowser, ScreenshotFormat format, string filePath)
        {
            byte[] imageBytes = await CaptureScreenshot(chromeBrowser, format);
            if (imageBytes == null)
                return;

            switch (format)
            {
                case ScreenshotFormat.jpeg:
                case ScreenshotFormat.png:
                case ScreenshotFormat.webp:
                    {
                        // 写入磁盘
                        File.WriteAllBytes(filePath, imageBytes);
                    }
                    break;
                case ScreenshotFormat.bmp:
                    {
                        // 将 byte[] 转换为 Image
                        using var ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                        using var image = Image.FromStream(ms, true);
                        image.Save(filePath, ImageFormat.Bmp);
                    }
                    break;
            }
        }
    }
}
