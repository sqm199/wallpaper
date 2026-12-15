using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lively.Common.Services
{
    public interface IDownloadService
    {
        /// <summary>
        /// 从指定的 URL 下载文件到给定的文件路径。
        /// </summary>
        /// <param name="url">文件的下载 URI。</param>
        /// <param name="filePath">目标文件路径。</param>
        /// <param name="progress">报告进度。
        /// 第一个参数是已下载大小（MB），第二个是总大小（MB）。</param>
        /// <param name="cancellationToken">用于取消下载操作的令牌。</param>
        /// <returns>下载完成时完成的 Task，失败时抛出异常。</returns>
        Task DownloadFile(Uri url, string filePath, IProgress<(double downloaded, double total)> progress, CancellationToken cancellationToken);

        /// <summary>
        /// 从指定的 URL 下载文件到给定的文件路径。
        /// </summary>
        /// <param name="url">文件的下载 URI。</param>
        /// <param name="filePath">目标文件路径。</param>
        Task DownloadFile(Uri url, string filePath);
    }
}