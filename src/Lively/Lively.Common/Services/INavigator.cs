using Lively.Models.Enums;
using System;

namespace Lively.Common.Services
{
    public interface INavigator<TPage> where TPage : struct, Enum
    {
        /// <summary>
        /// 内容页面更改时引发。
        /// </summary>
        event EventHandler<TPage>? ContentPageChanged;

        /// <summary>
        /// 应用的根框架。
        /// </summary>
        object? RootFrame { get; set; }

        /// <summary>
        /// 可导航的内部框架。必须在
        /// 调用任何方法之前设置。
        /// </summary>
        object? Frame { get; set; }

        /// <summary>
        /// 返回当前页面类型。
        /// </summary>
        TPage? CurrentPage { get; }

        /// <summary>
        /// 导航到给定枚举对应的页面。
        /// </summary>
        /// <param name="contentPage">要导航到的页面。</param>
        /// <param name="navArgs">导航期间传递给新页面的参数。</param>
        void NavigateTo(TPage contentPage, object? navArgs = null);

        /// <summary>
        /// 重新加载当前页面。
        /// </summary>
        void Reload();
    }
}
