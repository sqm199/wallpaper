using ImageMagick;
using Lively.Common.Helpers.Pinvoke;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Lively.Helpers
{
    public static class CaptureScreen
    {
        /// <summary>
        /// 捕获屏幕前景图像。
        /// </summary>
        /// <param name="savePath"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public static void CopyScreen(string savePath, int x, int y, int width, int height)
        {
            using (var screenBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var bmpGraphics = Graphics.FromImage(screenBmp))
                {
                    bmpGraphics.CopyFromScreen(x, y, 0, 0, screenBmp.Size);
                    screenBmp.Save(savePath, ImageFormat.Jpeg);
                }
            }
        }

        public static Bitmap CopyScreen(int x, int y, int width, int height)
        {
            var screenBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var bmpGraphics = Graphics.FromImage(screenBmp))
            {
                bmpGraphics.CopyFromScreen(x, y, 0, 0, screenBmp.Size);
                return screenBmp;
            }
        }

        /// <summary>
        /// 捕获窗口，即使不在前台也能工作。
        /// </summary>
        /// <param name="hWnd">窗口句柄</param>
        /// <returns></returns>
        public static Bitmap CaptureWindow(IntPtr hWnd)
        {
            NativeMethods.GetWindowRect(hWnd, out NativeMethods.RECT rect);
            var region = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);

            IntPtr winDc;
            IntPtr memoryDc;
            IntPtr bitmap;
            IntPtr oldBitmap;
            bool success;
            Bitmap result;

            winDc = NativeMethods.GetWindowDC(hWnd);
            memoryDc = NativeMethods.CreateCompatibleDC(winDc);
            bitmap = NativeMethods.CreateCompatibleBitmap(winDc, region.Width, region.Height);
            oldBitmap = NativeMethods.SelectObject(memoryDc, bitmap);

            success = NativeMethods.BitBlt(memoryDc, 0, 0, region.Width, region.Height, winDc, region.Left, region.Top, 
                NativeMethods.TernaryRasterOperations.SRCCOPY | NativeMethods.TernaryRasterOperations.CAPTUREBLT);

            try
            {
                if (!success)
                {
                    throw new Win32Exception();
                }

                result = Image.FromHbitmap(bitmap);
            }
            finally
            {
                NativeMethods.SelectObject(memoryDc, oldBitmap);
                NativeMethods.DeleteObject(bitmap);
                NativeMethods.DeleteDC(memoryDc);
                NativeMethods.ReleaseDC(hWnd, winDc);
            }
            return result;
        }

        /// <summary>
        /// 屏幕捕获并创建动态 gif。
        /// </summary>
        /// <param name="savePath">文件位置</param>
        /// <param name="x">捕获 x 偏移</param>
        /// <param name="y">捕获 y 偏移</param>
        /// <param name="width">捕获宽度</param>
        /// <param name="height">捕获高度</param>
        /// <param name="captureDelay">捕获帧之间的延迟</param>
        /// <param name="animeDelay">保存帧之间的延迟</param>
        /// <param name="totalFrames">要捕获的总帧数</param>
        /// <param name="progress">当前进度</param>
        /// <returns></returns>
        public static async Task CaptureGif(string savePath, int x, int y, int width, int height,
            int captureDelay, int animeDelay, int totalFrames, IProgress<int> progress)
        {
            await Task.Run(async () =>
            {
                var miArray = new MagickImage[totalFrames];
                try
                {
                    for (int i = 0; i < totalFrames; i++)
                    {
                        using (var bmp = CopyScreen(x, y, width, height))
                        {
                            miArray[i] = ToMagickImage(bmp);
                        }
                        await Task.Delay(captureDelay);
                        progress.Report((i + 1) * 100 / totalFrames);
                    }

                    using (MagickImageCollection collection = new MagickImageCollection())
                    {
                        for (int i = 0; i < totalFrames; i++)
                        {
                            collection.Add(miArray[i]);
                            collection[i].AnimationDelay = (uint)animeDelay;
                        }

                        // 可选：减少颜色数量
                        QuantizeSettings settings = new QuantizeSettings
                        {
                            Colors = 256,
                        };
                        collection.Quantize(settings);

                        // 可选：优化图像（图像应具有相同大小）。
                        collection.Optimize();
                        // 将图像保存到磁盘。
                        collection.Write(savePath);
                    }
                }
                finally
                {
                    for (int i = 0; i < totalFrames; i++)
                    {
                        miArray[i]?.Dispose();
                    }
                }
            });
        }

        #region helpers

        //参考：https://github.com/dlemstra/Magick.NET/issues/543
        public static MagickImage ToMagickImage(Bitmap bmp)
        {
            MagickImage mi = new MagickImage();
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Bmp);
                ms.Position = 0;
                mi.Read(ms);
            }
            return mi;
        }

        public static void ResizeAnimatedGif(string srcFile, string destFile, int width, int height)
        {
            // 从文件读取
            using (var collection = new MagickImageCollection(srcFile))
            {
                // 这将取消优化并更改为动画中该时间点图像的外观。
                // 更多信息：http://www.imagemagick.org/Usage/anim_basics/#coalesce
                collection.Coalesce();

                // 将集合中的每张图像缩放到宽度 200。当高度指定为零时，
                // 高度将按宽高比计算。
                foreach (var image in collection)
                {
                    image.Resize((uint)width, (uint)height);
                }

                // 保存结果
                collection.Write(destFile);
            }
        }

        #endregion //辅助方法
    }
}
