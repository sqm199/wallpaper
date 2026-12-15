namespace Lively.Models.Enums;

/// <summary>
/// 表示支持的各种壁纸类型。
/// </summary>
public enum WallpaperType
{
    /// <summary>
    /// 应用程序壁纸。
    /// </summary>
    app,
    /// <summary>
    /// 网页壁纸。
    /// </summary>
    web,
    /// <summary>
    /// 带音频可视化效果的网页。
    /// </summary>
    webaudio,
    /// <summary>
    /// 网页链接壁纸（仅用于 "Type" 选项卡，不用于 "Library"）。
    /// </summary>
    url,
    /// <summary>
    /// 基于 Bizhawk 模拟器的壁纸。
    /// </summary>
    bizhawk,
    /// <summary>
    /// Unity 游戏壁纸。
    /// </summary>
    unity,
    /// <summary>
    /// Godot 游戏壁纸。
    /// </summary>
    godot,
    /// <summary>
    /// 视频壁纸。
    /// </summary>
    video,
    /// <summary>
    /// 动画 GIF 壁纸。
    /// </summary>
    gif,
    /// <summary>
    /// 基于 Unity 的音频可视化壁纸，用于向后兼容 Lively v1.0 之前的版本。
    /// </summary>
    unityaudio,
    /// <summary>
    /// 视频流壁纸。
    /// </summary>
    videostream,
    /// <summary>
    /// 静态图片壁纸。
    /// </summary>
    picture,
    /*
    /// <summary>
    /// Animated sequence in HEIC file format (currently commented out).
    /// </summary>
    heic
    */
}
