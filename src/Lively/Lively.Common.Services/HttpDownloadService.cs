using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Lively.Common.Services
{
    public class HttpDownloadService : IDownloadService
    {
        private readonly IHttpClientFactory httpClientFactory;

        public HttpDownloadService(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public async Task DownloadFile(Uri url, string filePath, IProgress<(double downloaded, double total)> progress, CancellationToken cancellationToken)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                using var stream = File.Create(filePath);
                await DownloadFileAsync(url, stream, cancellationToken, (downloadedBytes, totalBytes) =>
                {
                    var downloadedInMB = Math.Truncate(ByteToMegabyte(downloadedBytes));
                    var totalInMB = Math.Truncate(ByteToMegabyte(totalBytes));
                    progress?.Report((downloadedInMB, totalInMB));
                });
            }
            catch (OperationCanceledException)
            {
                try
                {
                    // 如果取消则清理
                    File.Delete(filePath);
                }
                catch { /* 无需操作 */ }
            }
            catch (Exception)
            {
                try
                {
                    // 如果下载失败则清理
                    File.Delete(filePath);
                }
                catch { /* 无需操作 */ }
                throw;
            }
        }

        public async Task DownloadFile(Uri url, string filePath)
        {
            await DownloadFile(url, filePath, progress: null, cancellationToken: CancellationToken.None);
        }

        /// <summary>
        /// 从指定的 Uri 下载文件到指定的流
        /// </summary>
        /// <param name="cancellationToken">可选的 CancellationToken，用于取消正在进行的下载。</param>
        /// <param name="progressCallback">如果不为 null，将在下载进度更新时调用。第一个参数是截至目前已下载的字节数，第二个参数是下载完成后预期文件的总大小。</param>
        /// <returns>下载完成后会完成的任务。</returns>
        private async Task DownloadFileAsync(Uri uri, Stream toStream, CancellationToken cancellationToken = default, Action<long, long> progressCallback = null)
        {
            if (uri == null)
                throw new ArgumentNullException(nameof(uri));
            if (toStream == null)
                throw new ArgumentNullException(nameof(toStream));

            using var client = httpClientFactory.CreateClient();
            using HttpResponseMessage response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);

            if (progressCallback != null)
            {
                long length = response.Content.Headers.ContentLength ?? -1;
                using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                byte[] buffer = new byte[4096];
                int read;
                int totalRead = 0;
                while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    await toStream.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(false);
                    totalRead += read;
                    progressCallback.Invoke(totalRead, length);
                }
                Debug.Assert(totalRead == length || length == -1);
            }
            else
            {
                await response.Content.CopyToAsync(toStream).ConfigureAwait(false);
            }
        }

        static double ByteToMegabyte(double bytes)
        {
            return bytes / 1024f / 1024f;
        }
    }
}
