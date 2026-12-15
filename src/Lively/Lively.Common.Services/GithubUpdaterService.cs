using Lively.Common.Helpers;
using Lively.Models.Services;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Timer = System.Timers.Timer;

namespace Lively.Common.Services
{
    public sealed class GithubUpdaterService : IAppUpdaterService
    {
        //以毫秒为单位
        private readonly int fetchDelayError = 30 * 60 * 1000; //30 分钟
        private readonly int fetchDelayRepeat = 12 * 60 * 60 * 1000; //12 小时
        private readonly Timer retryTimer = new Timer();
        private static Architecture ProcessArch => RuntimeInformation.ProcessArchitecture;

        //public
        public AppUpdateStatus Status { get; private set; } = AppUpdateStatus.notchecked;
        public DateTime LastCheckTime { get; private set; } = DateTime.MinValue;
        public Version LastCheckVersion { get; private set; } = new Version(0, 0, 0, 0);
        public string LastCheckChangelog { get; private set; }
        public Uri LastCheckUri { get; private set; }
        public string LastCheckFileName { get; private set; }

        public event EventHandler<AppUpdaterEventArgs> UpdateChecked;

        public GithubUpdaterService()
        {
            retryTimer.Elapsed += RetryTimer_Elapsed;
            //设置重试延迟并不可靠，因为系统休眠/挂起时会重置。
            retryTimer.Interval = 5 * 60 * 1000;

            Debug.WriteLine("App Update checking is disabled in DEBUG mode.");
        }

        /// <summary>
        /// 定期检查更新。
        /// </summary>
        public void Start()
        {
            retryTimer.Start();
        }

        /// <summary>
        /// 停止定期更新检查。
        /// </summary>
        public void Stop()
        {
            if (retryTimer.Enabled)
            {
                retryTimer.Stop();
            }
        }

        private void RetryTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if ((DateTime.Now - LastCheckTime).TotalMilliseconds > (Status != AppUpdateStatus.error ? fetchDelayRepeat : fetchDelayError))
            {
                _ = CheckUpdate(0);
            }
        }

        public async Task<AppUpdateStatus> CheckUpdate(int fetchDelay)
        {
            // msix 已有内置更新程序，或在调试时跳过。
            if (PackageUtil.IsRunningAsPackaged || BuildInfoUtil.IsDebugBuild())
                return AppUpdateStatus.notchecked;

            try
            {
                await Task.Delay(fetchDelay);
                var (SetupUri, SetupFileName, SetupVersion) = await GetLatestRelease(Constants.ApplicationType.IsTestBuild);
                int verCompare = GithubUtil.CompareAssemblyVersion(SetupVersion);
                if (verCompare > 0)
                {
                    //有可用更新。
                    Status = AppUpdateStatus.available;
                }
                else if (verCompare < 0)
                {
                    //beta 版本。
                    Status = AppUpdateStatus.invalid;
                }
                else
                {
                    //已是最新。
                    Status = AppUpdateStatus.uptodate;
                }
                LastCheckUri = SetupUri;
                LastCheckVersion = SetupVersion;
                LastCheckFileName = SetupFileName;
            }
            catch (Exception e)
            {
                Debug.WriteLine("Update fetch error:" + e.ToString());
                Status = AppUpdateStatus.error;
            }
            LastCheckTime = DateTime.Now;

            UpdateChecked?.Invoke(this,
                new AppUpdaterEventArgs(Status,
                    LastCheckVersion,
                    LastCheckTime,
                    LastCheckUri,
                    LastCheckFileName));
            return Status;
        }

        public async Task<(Uri Url, string FileName, Version AppVersion)> GetLatestRelease(bool isBeta)
        {
            var userName = "rocksdanister";
            var repositoryName = isBeta ? "lively-beta" : "lively";
            var gitRelease = await GithubUtil.GetLatestRelease(userName, repositoryName);
            Version version = GithubUtil.GetVersion(gitRelease);

            // 获取最新的安装程序文件
            var arch = GetArchSetupString(ProcessArch);
            // 格式：lively_setup_ARCH_full_vXXXX.exe，XXXX - 4 位版本号，ARCH - x86、arm64
            var (fileName, url) = GithubUtil.GetAssetUrl(gitRelease, $"lively_setup_{arch}_full");
            if (fileName == null && ProcessArch == Architecture.X64)
            {
                // 后备方案，旧更新程序硬编码了架构值，因此为了向后兼容，最初的 x64 安装程序将命名为 x86。
                // 将来制作一个 x86 安装程序，用于下载并安装 x64 安装程序。
                // 从 Lively v2.1 起仅提供 x64 版本。
                (fileName, url) = GithubUtil.GetAssetUrl(gitRelease, $"lively_setup_x86_full");
            }

            return (url is null ? null : new Uri(url), fileName, version);
        }

        private static string GetArchSetupString(Architecture arch)
        {
            return arch switch
            {
                Architecture.X86 => "x86",
                Architecture.X64 => "x64",
                Architecture.Arm64 => "arm64",
                _ => throw new NotImplementedException(),
            };
        }
    }
}
