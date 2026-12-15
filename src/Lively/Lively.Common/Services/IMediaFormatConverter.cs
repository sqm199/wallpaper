using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Lively.Common.Services;

public interface IMediaFormatConverter
{
    /// <summary>
    /// 检查给定文件是否需要转换。
    /// </summary>
    /// <param name="filePath">输入文件路径。</param>
    /// <param name="outputExtension">应转换到的扩展名（包含点号，例如 ".webm"）。</param>
    /// <returns>需要转换则返回 true，否则返回 false。</returns>
    bool RequiresConversion(string filePath, out string outputExtension);

    /// <summary>
    /// 将给定文件转换为指定的输出格式。
    /// </summary>
    /// <param name="inputPath">输入文件路径。</param>
    /// <param name="outputPath">输出文件路径。</param>
    /// <returns>转换成功则返回 true，否则返回 false。</returns>
    Task<bool> TryConvertAsync(string inputPath, string outputPath);
}
