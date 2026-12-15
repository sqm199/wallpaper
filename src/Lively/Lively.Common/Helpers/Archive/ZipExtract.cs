using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lively.Common.Helpers.Archive
{
    public static class ZipExtract
    {

        /// <summary>
        /// 将 zip 文件解压到指定的输出目录。
        /// </summary>
        /// <param name="archivePath">源 .zip 路径。</param>
        /// <param name="outFolder">目标目录。</param>
        /// <param name="isLivelyFile">验证归档是否为 lively 壁纸格式，如果不是则抛出 Exception。</param>
        public static void ZipExtractFile(string archivePath, string outFolder, bool isLivelyFile)
        {
            using (Stream fsInput = File.OpenRead(archivePath))
            using (var zf = new ZipFile(fsInput))
            {

                if (isLivelyFile && zf.FindEntry("LivelyInfo.json", true) == -1)
                {
                    throw new Exception("LivelyInfo.json not found");
                }

                //long i = 0;
                foreach (ZipEntry zipEntry in zf)
                {
                    //progress
                    //float percentage = (float)++i / zf.Count;
                    //Debug.WriteLine(percentage + " " + zipEntry.Name);

                    if (!zipEntry.IsFile)
                    {
                        // 忽略目录
                        continue;
                    }

                    String entryFileName = zipEntry.Name;
                    // 从条目中移除文件夹：
                    //entryFileName = Path.GetFileName(entryFileName);
                    // 可选：在此处将条目名称与选择列表进行匹配，
                    // 以按需跳过。
                    // 解压后的长度可在 zipEntry.Size 属性中获取。

                    // 在此处按需操作输出文件名。
                    var fullZipToPath = Path.Combine(outFolder, entryFileName);
                    var directoryName = Path.GetDirectoryName(fullZipToPath);
                    if (directoryName.Length > 0)
                    {
                        Directory.CreateDirectory(directoryName);
                    }

                    // 4K 最佳
                    var buffer = new byte[4096];

                    // 以缓冲块的形式解压文件。这与解压到文件完整大小的缓冲区
                    // 一样快，但不会浪费内存。
                    // 即使发生异常，"using" 也会关闭流。
                    using (var zipStream = zf.GetInputStream(zipEntry))
                    using (Stream fsOutput = File.Create(fullZipToPath))
                    {
                        StreamUtils.Copy(zipStream, fsOutput, buffer);
                    }
                }
            }
        }

        /// <summary>
        /// 按文件名顺序解压 zip 文件：0.zip、1.zip ...
        /// </summary>
        /// <param name="currentBundleVer">起始文件名</param>
        /// <param name="sourceDir">源文件夹</param>
        /// <param name="destinationDir">要解压到的文件夹</param>
        /// <returns>最后解压的文件名</returns>
        public static int ExtractAssetBundle(int currentBundleVer, string sourceDir, string destinationDir)
        {
            int maxExtracted = currentBundleVer;
            try
            {
                //壁纸包的文件名为 0.zip、1.zip ...
                var sortedBundles = Directory.GetFiles(sourceDir).OrderBy(x => x);

                foreach (var item in sortedBundles)
                {
                    if (int.TryParse(Path.GetFileNameWithoutExtension(item), out int val))
                    {
                        if (val > maxExtracted)
                        {
                            //解压过程中如果文件已存在将被覆盖。
                            ZipExtractFile(item, destinationDir, false);
                            maxExtracted = val;
                        }
                    }
                }
            }
            catch { /* 待办 */ }
            return maxExtracted;
        }
    }
}
