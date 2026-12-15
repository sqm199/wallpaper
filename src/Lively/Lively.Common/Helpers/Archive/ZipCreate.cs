using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lively.Common.Helpers.Archive
{
    public static class ZipCreate
    {
        public class FileData
        {
            public List<string> Files { get; set; }
            public string ParentDirectory { get; set; }
        }

        /// <summary>
        /// 从文件夹列表创建 zip 文件。
        /// </summary>
        /// <param name="outPathname">目标 .zip 文件路径。</param>
        /// <param name="folders">源文件夹路径。</param>
        public static void CreateZip(string outPathname, List<string> folders)
        {
            using (FileStream fsOut = File.Create(outPathname))
            using (var zipStream = new ZipOutputStream(fsOut))
            {
                //0-9，9 为最高压缩级别
                zipStream.SetLevel(9);

                for (int i = 0; i < folders.Count; i++)
                {
                    var folder = folders[i];
                    int folderOffset = folder.Length + (folder.EndsWith("\\") ? 0 : 1);
                    var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories);
                    for (int j = 0; j < files.Length; j++)
                    {
                        var file = files[j];
                        var fi = new FileInfo(file);

                        // 根据文件夹生成 zip 中的名称
                        var entryName = file.Substring(folderOffset);

                        // 从名称中移除驱动器并修正斜杠方向
                        entryName = ZipEntry.CleanName(entryName);

                        var newEntry = new ZipEntry(entryName);

                        // 注意 zip 格式的时间精度为 2 秒
                        newEntry.DateTime = fi.LastWriteTime;

                        // 为了让 zip 能被 WinXP 和 Server2003 的内置解压器、
                        // WinZip 8、Java 及其他较旧的代码解压，需要执行以下操作之一：
                        // 指定 UseZip64.Off，或设置 Size。
                        // 如果文件可能大于 4GB，或者不需要 WinXP 内置兼容性，
                        // 则两者都不需要，但 zip 将采用 Zip64 格式，并非所有工具都能识别。
                        // zipStream.UseZip64 = UseZip64.Off;
                        newEntry.Size = fi.Length;

                        zipStream.PutNextEntry(newEntry);

                        // 以缓冲块的形式压缩文件
                        // 即使发生异常，"using" 也会关闭流
                        var buffer = new byte[4096];
                        using (FileStream fsInput = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            StreamUtils.Copy(fsInput, zipStream, buffer);
                        }
                        zipStream.CloseEntry();
                    }
                }
            }
        }

        /// <summary>
        /// 从文件列表创建 zip。
        /// </summary>
        /// <example>
        /// 使用方法：
        /// <code>
        /// class TestClass
        /// {
        ///     static int Main()
        ///     {
        ///         var filesList = new List<ZipOperations.FileData>();
        ///         
        ///         var files1 = new List<string>() {"K:\\ziptest\\info\\f1.txt", "K:\\ziptest\\info\\subfolder\\f2.txt"};
        ///         filesList.Add(new ZipOperations.FileData() { files = files1, parentDirectory = "K:\\ziptest\\info"});
        /// 
        ///         var files2 = new List<string>();
        ///         files2.AddRange(Directory.GetFiles("K:\\ziptest\\folder\\", "*.*", SearchOption.AllDirectories));
        ///         filesList.Add(new ZipOperations.FileData() { files = files2, parentDirectory = "K:\\ziptest\\folder"});
        ///
        ///         ZipOperations.CreateZip("K:\\ziptest\\test.zip", filesList);
        ///     }
        /// }
        /// </code>
        /// </example>
        /// <param name="outPathname">目标 .zip 文件路径。</param>
        /// <param name="fileData">文件列表及其对应的父目录。</param>
        public static void CreateZip(string outPathname, List<FileData> fileData)
        {
            using (FileStream fsOut = File.Create(outPathname))
            using (var zipStream = new ZipOutputStream(fsOut))
            {
                //0-9，9 为最高压缩级别
                zipStream.SetLevel(9);

                for (int i = 0; i < fileData.Count; i++)
                {
                    var item = fileData[i];
                    int folderOffset = item.ParentDirectory.Length + (item.ParentDirectory.EndsWith("\\") ? 0 : 1);
                    for (int j = 0; j < item.Files.Count; j++)
                    {
                        var file = item.Files[j];
                        var fi = new FileInfo(file);

                        // 根据文件夹生成 zip 中的名称
                        var entryName = file.Substring(folderOffset);

                        // 从名称中移除驱动器并修正斜杠方向
                        entryName = ZipEntry.CleanName(entryName);

                        var newEntry = new ZipEntry(entryName);

                        // 注意 zip 格式的时间精度为 2 秒
                        newEntry.DateTime = fi.LastWriteTime;

                        // 为了让 zip 能被 WinXP 和 Server2003 的内置解压器、
                        // WinZip 8、Java 及其他较旧的代码解压，需要执行以下操作之一：
                        // 指定 UseZip64.Off，或设置 Size。
                        // 如果文件可能大于 4GB，或者不需要 WinXP 内置兼容性，
                        // 则两者都不需要，但 zip 将采用 Zip64 格式，并非所有工具都能识别。
                        // zipStream.UseZip64 = UseZip64.Off;
                        newEntry.Size = fi.Length;

                        zipStream.PutNextEntry(newEntry);

                        // 以缓冲块的形式压缩文件
                        // 即使发生异常，"using" 也会关闭流
                        var buffer = new byte[4096];
                        using (FileStream fsInput = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            StreamUtils.Copy(fsInput, zipStream, buffer);
                        }
                        zipStream.CloseEntry();
                    }
                }
            }
        }
    }
}
