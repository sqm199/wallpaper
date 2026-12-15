namespace Lively.Models.Enums;

// 参考：https://mpv.io/manual/master/#options-target-colorspace-hint-mode
public enum TargetColorspaceHintMode
{
    /// <summary>
    /// 使用基于目标显示器能力的元数据。
    /// </summary>
    target,

    /// <summary>
    /// 使用源内容的元数据。
    /// 让 Windows/合成器处理任何色彩空间映射（"HDR passthrough" 模式）。
    /// </summary>
    source,

    /// <summary>
    /// 与 Source 类似，但使用动态的逐场景元数据（实验性）。
    /// 需要能够响应元数据变化的显示器。
    /// </summary>
    sourceDynamic
}
