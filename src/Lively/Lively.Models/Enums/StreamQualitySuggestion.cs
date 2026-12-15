namespace Lively.Models.Enums;

/// <summary>
/// 表示建议的流媒体质量级别。
/// </summary>
public enum StreamQualitySuggestion
{
    /// <summary>
    /// 最低流媒体质量 (144p)。
    /// </summary>
    Lowest,
    /// <summary>
    /// 低流媒体质量 (240p)。
    /// </summary>
    Low,
    /// <summary>
    /// 中低流媒体质量 (360p)。
    /// </summary>
    LowMedium,
    /// <summary>
    /// 中等流媒体质量 (480p)。
    /// </summary>
    Medium,
    /// <summary>
    /// 中高流媒体质量 (720p)。
    /// </summary>
    MediumHigh,
    /// <summary>
    /// 高流媒体质量 (1080p)。
    /// </summary>
    High,
    /// <summary>
    /// 最高流媒体质量 (1081p)。
    /// </summary>
    Highest
}