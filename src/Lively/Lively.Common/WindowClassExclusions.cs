using System;
using System.Collections.Generic;

namespace Lively.Common
{
    public static class WindowClassExclusions
    {
        public static HashSet<string> DesktopClasses => new(StringComparer.OrdinalIgnoreCase)
        {
            // 桌面
            "WorkerW",
            "Progman",
            // 开始菜单、任务视图 (win10)、操作中心等
            "Windows.UI.Core.CoreWindow",
            // Alt+Tab 屏幕 (win10)
            "MultitaskingViewFrame",
            // 任务视图 (win11)
            "XamlExplorerHostIslandWindow",
            // 小组件窗口 (win11)
            "WindowsDashboard",
            // 任务栏
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            // 系统托盘通知图标展开的弹出窗口
            "NotifyIconOverflowWindow",
            // Rainmeter 小组件
            "RainmeterMeterWindow",
            // Coodesker，参考：https://github.com/rocksdanister/lively/issues/760
            "_cls_desk_"
        };
    }
}
