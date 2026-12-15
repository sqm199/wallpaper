namespace Lively.Models.Enums;

/// <summary>
/// 定义壁纸音频如何在多个显示器之间路由。
/// </summary>
public enum DisplayAudioMode
{
    /// <summary>
    /// 仅在用户选择的显示器上播放音频。
    /// </summary>
    selection,
    /// <summary>
    /// 在所有活动显示器上播放音频。
    /// </summary>
    all
}
