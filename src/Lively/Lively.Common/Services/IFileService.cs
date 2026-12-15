using Lively.Models.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lively.Common.Services
{
    public interface IFileService
    {
        /// <summary>
        /// 提示用户选择一个或多个文件，可按文件类型进行可选筛选。
        /// </summary>
        /// <param name="filters">
        /// 文件类型筛选器的集合。每个筛选器是一个元组，包含：
        /// - <c>label</c>：描述文件类型的字符串。
        /// - <c>extensions</c>：文件扩展名数组。
        ///
        /// 示例：<c>[("Pictures", new[] { ".jpeg", ".jpg", ".png", ".gif" })]</c>
        /// </param>
        /// <param name="multipleFile">是否可以选择多个文件。默认值为 <c>false</c>。</param>
        public Task<IReadOnlyList<string>> PickFileAsync(IEnumerable<(string label, string[] extensions)> filters, bool multipleFile = false);

        public Task<IReadOnlyList<string>> PickFileAsync(WallpaperType type, bool multipleFile = false);

        public Task<IReadOnlyList<string>> PickWallpaperFile(bool multipleFile = false);

        public Task<string> PickSaveFileAsync(string suggestedFileName, IEnumerable<(string label, string[] extensions)> fileTypeChoices);

        public Task<string> PickFolderAsync(string[] filters);

        public Task OpenFolderAsync(string path);
    }
}
