using Lively.Models;
using Lively.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lively.Factories
{
    public interface IWebView2UserDataFactory
    {
        /// <summary>
        /// 返回基于壁纸排列方式和显示器的 WebView2 实例用户数据文件夹路径。
        /// <list type="bullet">
        /// <item><description>每屏：<c>PerScreen/Monitor_{index}</c></description></item>
        /// <item><description>跨屏：<c>Span</c></description></item>
        /// <item><description>复制：<c>Duplicate</c></description></item>
        /// </list>
        /// 以打包应用运行时，尝试解析重定向后的 LocalCache 路径。
        /// </summary>
        string GetUserDataFolder(WallpaperArrangement arrangement, DisplayMonitor display);

        /// <summary>
        /// 返回 WebView2 的临时用户数据文件夹路径。
        /// <para>
        /// WebView2 目前不支持内存缓存模式
        /// （参见：https://github.com/MicrosoftEdge/WebView2Feedback/issues/3637），
        /// 因此改为使用临时目录来存储配置文件数据。
        /// </para>
        /// <para>
        /// 具体行为取决于打包方式：
        /// </para>
        /// <list type="bullet">
        ///   <item>
        ///     <description>非打包运行时：使用 <see cref="Constants.CommonPaths.CefRootCacheDir"/> 作为基础路径。</description>
        ///   </item>
        ///   <item>
        ///     <description>打包（MSIX）运行时：使用 <see cref="PackageUtil.ValidateAndResolvePath"/> 解析路径。</description>
        ///   </item>
        ///   <item>
        ///     <description>通过追加随机名称，始终返回唯一的文件夹。</description>
        ///   </item>
        /// </list>
        /// </summary>
        string GetTempUserDataFolder();
    }
}
