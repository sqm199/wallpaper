using Lively.Models.Enums;
using System.Collections.Generic;

namespace Lively.Models
{
    /// <summary>
    /// livelyinfo.json 壁纸元数据文件结构。
    /// </summary>
    public class LivelyInfoModel
    {
        public string AppVersion { get; set; }
        public string Title { get; set; }
        public string Thumbnail { get; set; }
        public string Preview { get; set; } //预览片段
        public string Desc { get; set; }
        public string Author { get; set; }
        public string License { get; set; }
        public string Contact { get; set; }
        public WallpaperType Type { get; set; }
        public string FileName { get; set; }
        public string Arguments { get; set; } //启动命令行参数
        public bool IsAbsolutePath { get; set; } //用于自动生成的磁贴：为 true 时，用户打开的壁纸……FileName 将是完整文件路径。
        public string Id { get; set; } //图库壁纸 ID
        public List<string> Tags { get; set; }
        public int Version { get; set; } //壁纸版本
        public LivelyInfoModel()
        {
            AppVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            Title = null;
            Thumbnail = null;
            Preview = null;
            Type = WallpaperType.web;
            FileName = null;
            Desc = null;
            Author = null;
            License = null;
            Contact = null;
            Arguments = null;
            IsAbsolutePath = false;
            Id = null;
            Tags = null;
            Version = 0;
        }

        public LivelyInfoModel(LivelyInfoModel info)
        {
            AppVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            Title = info.Title;
            Thumbnail = info.Thumbnail;
            Preview = info.Preview;
            Type = info.Type;
            FileName = info.FileName;
            Desc = info.Desc;
            Author = info.Author;
            Contact = info.Contact;
            License = info.License;
            Arguments = info.Arguments;
            IsAbsolutePath = info.IsAbsolutePath;
            Id = info.Id;
            Tags = info.Tags;
            Version = info.Version;
        }
    }
}
