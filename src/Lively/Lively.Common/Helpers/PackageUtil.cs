using Lively.Common.Helpers.Pinvoke;
using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Lively.Common.Helpers;

public static class PackageUtil
{
    private const uint FILE_READ_EA = 0x0008;
    private const uint FILE_SHARE_READ = 0x00000001;
    private const uint FILE_SHARE_WRITE = 0x00000002;
    private const uint FILE_SHARE_DELETE = 0x00000004;
    private const uint OPEN_EXISTING = 3;
    private const uint FILE_FLAG_BACKUP_SEMANTICS = 0x02000000;
    private const long APPMODEL_ERROR_NO_PACKAGE = 15700;
    private const uint ERROR_SUCCESS = 0;

    public static bool IsRunningAsPackaged { get; } = IsPackaged();

    public static string GetPackageFamilyName()
    {
        if (!IsRunningAsPackaged)
            throw new InvalidOperationException("Not running as packaged.");

        int length = 0;
        var packageFullName = new StringBuilder(0);
        _ = NativeMethods.GetCurrentPackageFullName(ref length, packageFullName);
        packageFullName = new StringBuilder(length);
        var hr = NativeMethods.GetCurrentPackageFullName(ref length, packageFullName);
        if (hr != ERROR_SUCCESS)
            throw new Win32Exception(hr);

        return packageFullName.ToString();
    }

    public static string GetPackagedLocalAppDataPath()
    {
        if (!IsRunningAsPackaged)
            throw new InvalidOperationException("Not running as packaged.");

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var packageFamilyName = GetPackageFamilyName();
        return Path.Combine(localAppData, "Packages", packageFamilyName, "LocalCache", "Local", Constants.ApplicationType.Name);
    }

    /// <summary>
    /// 解析给定 <paramref name="path"/> 的真实文件系统路径。
    /// - 在非打包（非 MSIX）模式下：仅检查文件或目录是否存在，若存在则返回相同路径，
    ///   否则抛出 <see cref="FileNotFoundException"/>。
    /// - 在打包（MSIX）模式下：解析虚拟化路径。如果虚拟化路径和真实路径都存在，
    ///   结果取决于 <c>GetFinalPathNameByHandle</c> 的返回值。
    /// </summary>
    public static string ValidateAndResolvePath(string path)
    {
        if (!IsRunningAsPackaged)
        {
            if (File.Exists(path) || Directory.Exists(path))
                return path;

            throw new FileNotFoundException();
        }

        // 调用方必须在清单中设置 <longPathAware>true；否则需要在路径前添加 @"\\?\"
        // 在 .NET Core 5+ 中默认如此。
        using var handle = NativeMethods.CreateFile(path,
            FILE_READ_EA,
            FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE,
            IntPtr.Zero,
            OPEN_EXISTING,
            FILE_FLAG_BACKUP_SEMANTICS,
            IntPtr.Zero);

        if (handle.IsInvalid)
            throw new Win32Exception(Marshal.GetLastWin32Error());

        return GetFinalPath(handle);
    }

    private static bool IsPackaged()
    {
        var length = 0;
        var packageFullName = new StringBuilder(0);
        _ = NativeMethods.GetCurrentPackageFullName(ref length, packageFullName);
        packageFullName = new StringBuilder(length);
        var hr = NativeMethods.GetCurrentPackageFullName(ref length, packageFullName);
        return hr != APPMODEL_ERROR_NO_PACKAGE;
    }

    private static string GetFinalPath(SafeFileHandle handle)
    {
        var sb = new StringBuilder(512);
        uint result = NativeMethods.GetFinalPathNameByHandle(handle, sb, (uint)sb.Capacity, 0);
        if (result == 0)
            throw new Win32Exception(Marshal.GetLastWin32Error());

        // 如果缓冲区太小，则按精确大小重试
        if (result > sb.Capacity)
        {
            sb.Capacity = (int)result;
            result = NativeMethods.GetFinalPathNameByHandle(handle, sb, (uint)sb.Capacity, 0);
            if (result == 0)
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        // Windows 会在长路径前添加 "\\?\"。
        var prefix = @"\\?\";
        var finalPath = sb.ToString();
        return finalPath.StartsWith(prefix) ? finalPath.Substring(prefix.Length) : finalPath;
    }
}
