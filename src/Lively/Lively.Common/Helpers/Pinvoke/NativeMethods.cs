using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Lively.Common.Helpers.Pinvoke
{
#pragma warning disable CA1707, CA1401, CA1712
    public static class NativeMethods
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        public static extern uint ExtractIconEx(string szFileName, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder packageFullName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern uint GetFinalPathNameByHandle(
            SafeFileHandle hFile,
            StringBuilder lpszFilePath,
            uint cchFilePath,
            uint dwFlags);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern SafeFileHandle CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("user32.dll")]
        public static extern IntPtr GetThreadDpiAwarenessContext();

        [DllImport("user32.dll")]
        public static extern DPI_AWARENESS GetAwarenessFromDpiAwarenessContext(IntPtr dpiContext);

        public enum DPI_AWARENESS
        {
            DPI_UNAWARE = 0,
            SYSTEM_AWARE = 1,
            PER_MONITOR_AWARE = 2
        }

        public enum MonitorDpiType
        {
            MDT_Effective_DPI = 0,
            MDT_Angular_DPI = 1,
            MDT_Raw_DPI = 2,
            MDT_Default = MDT_Effective_DPI
        }

        [DllImport("Shcore.dll")]
        public static extern int GetDpiForMonitor(IntPtr hmonitor, MonitorDpiType dpiType, out uint dpiX, out uint dpiY);

        public enum GetAncestorFlags
        {
            /// <summary>
            /// 检索父窗口。与 GetParent 函数不同，此操作不包含所有者窗口。
            /// </summary>
            GetParent = 1,
            /// <summary>
            /// 通过沿父窗口链向上查找，检索根窗口。
            /// </summary>
            GetRoot = 2,
            /// <summary>
            /// 通过沿 GetParent 返回的父窗口和所有者窗口链向上查找，检索所拥有的根窗口。
            /// </summary>
            GetRootOwner = 3
        }

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern IntPtr GetAncestor(IntPtr hwnd, GetAncestorFlags flags);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool QueryFullProcessImageName([In] IntPtr hProcess, [In] int dwFlags, [Out] StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        public static extern void DwmSetWindowAttribute(IntPtr hwnd,
                                                 DWMWINDOWATTRIBUTE attribute,
                                                 ref DWM_WINDOW_CORNER_PREFERENCE pvAttribute,
                                                 uint cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        public enum DWMWINDOWATTRIBUTE
        {
            NCRenderingEnabled = 1,
            NCRenderingPolicy,
            TransitionsForceDisabled,
            AllowNCPaint,
            CaptionButtonBounds,
            NonClientRtlLayout,
            ForceIconicRepresentation,
            Flip3DPolicy,
            ExtendedFrameBounds,
            HasIconicBitmap,
            DisallowPeek,
            ExcludedFromPeek,
            Cloak,
            Cloaked,
            FreezeRepresentation,
            PassiveUpdateMode,
            UseHostBackdropBrush,
            UseImmersiveDarkMode = 20,
            WindowCornerPreference = 33,
            BorderColor,
            CaptionColor,
            TextColor,
            VisibleFrameBorderThickness,
            Last
        }

        public enum DWM_WINDOW_CORNER_PREFERENCE
        {
            DWMWCP_DEFAULT = 0,
            DWMWCP_DONOTROUND = 1,
            DWMWCP_ROUND = 2,
            DWMWCP_ROUNDSMALL = 3
        }

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr LoadImage(IntPtr hinst, string lpszName, uint uType,
            int cxDesired, int cyDesired, uint fuLoad);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);

        [DllImport("User32")]
        public static extern int GetDpiForWindow(IntPtr hwnd);

        #region screensaver

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool LockWorkStation();


        [DllImport("User32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCursorPos(out POINT lpPoint);

        public enum QUERY_USER_NOTIFICATION_STATE
        {
            QUNS_NOT_PRESENT = 1,
            QUNS_BUSY = 2,
            QUNS_RUNNING_D3D_FULL_SCREEN = 3,
            QUNS_PRESENTATION_MODE = 4,
            QUNS_ACCEPTS_NOTIFICATIONS = 5,
            QUNS_QUIET_TIME = 6
        };

        [DllImport("shell32.dll")]
        public static extern int SHQueryUserNotificationState(out QUERY_USER_NOTIFICATION_STATE pquns);

        #endregion //屏幕保护程序

        #region undocumented 

        //未记录文档，将来可能会被移除或更改。

        [DllImport("ntdll.dll", PreserveSig = false)]
        public static extern void NtSuspendProcess(IntPtr processHandle);

        [DllImport("ntdll.dll", PreserveSig = false, SetLastError = true)]
        public static extern void NtResumeProcess(IntPtr processHandle);

        #endregion //未记录文档

        #region gdi

        /// <summary>
        ///     指定光栅操作代码。这些代码定义如何将
        ///     源矩形的颜色数据与目标矩形的颜色数据组合，
        ///     以获得最终颜色。
        /// </summary>
        public enum TernaryRasterOperations : uint
        {
            /// <summary>dest = source</summary>
            SRCCOPY = 0x00CC0020,
            /// <summary>dest = source OR dest</summary>
            SRCPAINT = 0x00EE0086,
            /// <summary>dest = source AND dest</summary>
            SRCAND = 0x008800C6,
            /// <summary>dest = source XOR dest</summary>
            SRCINVERT = 0x00660046,
            /// <summary>dest = source AND (NOT dest)</summary>
            SRCERASE = 0x00440328,
            /// <summary>dest = (NOT source)</summary>
            NOTSRCCOPY = 0x00330008,
            /// <summary>dest = (NOT src) AND (NOT dest)</summary>
            NOTSRCERASE = 0x001100A6,
            /// <summary>dest = (source AND pattern)</summary>
            MERGECOPY = 0x00C000CA,
            /// <summary>dest = (NOT source) OR dest</summary>
            MERGEPAINT = 0x00BB0226,
            /// <summary>dest = pattern</summary>
            PATCOPY = 0x00F00021,
            /// <summary>dest = DPSnoo</summary>
            PATPAINT = 0x00FB0A09,
            /// <summary>dest = pattern XOR dest</summary>
            PATINVERT = 0x005A0049,
            /// <summary>dest = (NOT dest)</summary>
            DSTINVERT = 0x00550009,
            /// <summary>dest = BLACK</summary>
            BLACKNESS = 0x00000042,
            /// <summary>dest = WHITE</summary>
            WHITENESS = 0x00FF0062,
            /// <summary>
            /// 按屏幕上显示的样子捕获窗口。这包括分层窗口，
            /// 例如 AllowsTransparency="true" 的 WPF 窗口
            /// </summary>
            CAPTUREBLT = 0x40000000
        }

        /// <summary>
        ///    执行颜色数据的位块传输，该颜色数据对应于
        ///    源设备上下文中指定矩形区域的像素，
        ///    并将其传输到目标设备上下文中。
        /// </summary>
        /// <param name="hdc">目标设备上下文的句柄。</param>
        /// <param name="nXDest">目标矩形最左侧的 x 坐标（以像素为单位）。</param>
        /// <param name="nYDest">目标矩形最顶部的 y 坐标（以像素为单位）。</param>
        /// <param name="nWidth">源矩形和目标矩形的宽度（以像素为单位）。</param>
        /// <param name="nHeight">源矩形和目标矩形的高度（以像素为单位）。</param>
        /// <param name="hdcSrc">源设备上下文的句柄。</param>
        /// <param name="nXSrc">源矩形最左侧的 x 坐标（以像素为单位）。</param>
        /// <param name="nYSrc">源矩形最顶部的 y 坐标（以像素为单位）。</param>
        /// <param name="dwRop">光栅操作代码。</param>
        /// <returns>
        ///    如果操作成功，则为 <c>true</c>，否则为 <c>false</c>。要获取扩展错误信息，请调用 <see cref="System.Runtime.InteropServices.Marshal.GetLastWin32Error"/>。
        /// </returns>
        [DllImport("gdi32.dll", EntryPoint = "BitBlt", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool BitBlt([In] IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight, [In] IntPtr hdcSrc, int nXSrc, int nYSrc, TernaryRasterOperations dwRop);

        /// <summary>
        ///        创建与指定设备上下文所关联设备兼容的位图。
        /// </summary>
        /// <param name="hdc">设备上下文的句柄。</param>
        /// <param name="nWidth">位图的宽度，以像素为单位。</param>
        /// <param name="nHeight">位图的高度，以像素为单位。</param>
        /// <returns>如果函数成功，返回值是兼容位图 (DDB) 的句柄。如果函数失败，返回值是 <see cref="System.IntPtr.Zero"/>。</returns>
        [DllImport("gdi32.dll", EntryPoint = "CreateCompatibleBitmap")]
        public static extern IntPtr CreateCompatibleBitmap([In] IntPtr hdc, int nWidth, int nHeight);

        /// <summary>删除指定的设备上下文 (DC)。</summary>
        /// <param name="hdc">设备上下文的句柄。</param>
        /// <returns><para>如果函数成功，返回值非零。</para><para>如果函数失败，返回值为零。</para></returns>
        /// <remarks>应用程序不得删除其句柄通过调用 <c>GetDC</c> 函数获得的 DC。而必须调用 <c>ReleaseDC</c> 函数来释放该 DC。</remarks>
        [DllImport("gdi32.dll", EntryPoint = "DeleteDC")]
        public static extern bool DeleteDC([In] IntPtr hdc);

        /// <summary>将对象选入指定的设备上下文 (DC)。新对象将替换同一类型的先前对象。</summary>
        /// <param name="hdc">DC 的句柄。</param>
        /// <param name="hgdiobj">要选择的对象的句柄。</param>
        /// <returns>
        ///   <para>如果所选对象不是区域且函数成功，返回值是被替换对象的句柄。如果所选对象是区域且函数成功，返回值是下列值之一。</para>
        ///   <para>SIMPLEREGION - 区域由单个矩形组成。</para>
        ///   <para>COMPLEXREGION - 区域由多个矩形组成。</para>
        ///   <para>NULLREGION - 区域为空。</para>
        ///   <para>如果发生错误且所选对象不是区域，返回值为 <c>NULL</c>。否则为 <c>HGDI_ERROR</c>。</para>
        /// </returns>
        /// <remarks>
        ///   <para>此函数返回指定类型的先前选中的对象。应用程序在使用新对象完成绘制后，应始终用原始的默认对象替换新对象。</para>
        ///   <para>应用程序不能同时将一个位图选入多个 DC。</para>
        ///   <para>ICM：如果所选对象是画笔或钢笔，则执行色彩管理。</para>
        /// </remarks>
        [DllImport("gdi32.dll", EntryPoint = "SelectObject")]
        public static extern IntPtr SelectObject([In] IntPtr hdc, [In] IntPtr hgdiobj);

        /// <summary>
        ///        创建与指定设备兼容的内存设备上下文 (DC)。
        /// </summary>
        /// <param name="hdc">现有 DC 的句柄。如果此句柄为 NULL，
        ///        则该函数创建与应用程序当前屏幕兼容的内存 DC。</param>
        /// <returns>
        ///        如果函数成功，返回值是内存 DC 的句柄。
        ///        如果函数失败，返回值是 <see cref="System.IntPtr.Zero"/>。
        /// </returns>
        [DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC", SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC([In] IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        [DllImport("gdi32.dll", SetLastError = true)]
        public static extern uint GetPixel(IntPtr dc, int x, int y);

        #endregion //gdi

        #region life cycle

        public const int HWND_BROADCAST = 0xffff;

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern System.IntPtr GetCommandLine();

        [DllImport("user32")]
        public static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);

        [DllImport("user32")]
        public static extern int RegisterWindowMessage(string message);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern int RegisterApplicationRestart([MarshalAs(UnmanagedType.LPWStr)] string commandLineArgs, int Flags);

        [Flags]
        public enum RestartFlags
        {
            /// <summary>
            /// 无重启限制
            /// </summary>
            NONE = 0,
            /// <summary>
            /// 如果进程因未处理异常而终止，则不重启
            /// </summary>
            RESTART_NO_CRASH = 1,
            /// <summary>
            /// 如果进程因应用程序无响应而终止，则不重启
            /// </summary>
            RESTART_NO_HANG = 2,
            /// <summary>
            /// 如果进程因安装更新而终止，则不重启
            /// </summary>
            RESTART_NO_PATCH = 4,
            /// <summary>
            /// 如果进程因更新导致计算机重启而终止，则不重启
            /// </summary>
            RESTART_NO_REBOOT = 8
        }

        #endregion // 生命周期

        public delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumChildWindows(IntPtr window, EnumWindowProc callback, IntPtr i);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool DebugActiveProcess(uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool DebugActiveProcessStop(uint dwProcessId);

        public const int BM_CLICK = 0x00F5; //左键单击

        [DllImport("user32.dll")]
        public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO
        {
            public static readonly int SizeOf = Marshal.SizeOf(typeof(LASTINPUTINFO));

            [MarshalAs(UnmanagedType.U4)]
            public UInt32 cbSize;
            [MarshalAs(UnmanagedType.U4)]
            public UInt32 dwTime;
        }

        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);


        [DllImport("user32.dll")]
        public static extern int GetClassName(int hWnd, StringBuilder lpClassName, int nMaxCount);

        #region windows message

        public enum SHOWWINDOW : uint
        {
            SW_HIDE = 0,
            SW_SHOWNORMAL = 1,
            SW_NORMAL = 1,
            SW_SHOWMINIMIZED = 2,
            SW_SHOWMAXIMIZED = 3,
            SW_MAXIMIZE = 3,
            SW_SHOWNOACTIVATE = 4,
            SW_SHOW = 5,
            SW_MINIMIZE = 6,
            SW_SHOWMINNOACTIVE = 7,
            SW_SHOWNA = 8,
            SW_RESTORE = 9,
            SW_SHOWDEFAULT = 10,
            SW_FORCEMINIMIZE = 11,
            SW_MAX = 11,
        }

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool PostMessage(HandleRef hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("User32.dll", EntryPoint = "PostMessageW", CallingConvention = CallingConvention.Winapi
        , CharSet = CharSet.Unicode)]
        public extern static IntPtr PostMessageW(IntPtr hWnd, Int32 Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("User32.dll", EntryPoint = "PostMessageW", CallingConvention = CallingConvention.Winapi, CharSet = CharSet.Unicode)]
        public extern static IntPtr PostMessageW(IntPtr hWnd, Int32 Msg, IntPtr wParam, UIntPtr lParam);

        /// <summary>
        /// Windows 消息
        /// 定义于 Windows SDK v6.1 的 winuser.h 中
        /// 文档摘自 MSDN。
        /// </summary>
        public enum WM : uint
        {
            /// <summary>
            /// WM_NULL 消息不执行任何操作。如果应用程序想要发送一条接收窗口将忽略的消息，则发送 WM_NULL 消息。
            /// </summary>
            NULL = 0x0000,
            /// <summary>
            /// 当应用程序请求通过调用 CreateWindowEx 或 CreateWindow 函数创建窗口时，会发送 WM_CREATE 消息。（该消息在函数返回之前发送。）新窗口的窗口过程在窗口创建之后、变为可见之前接收此消息。
            /// </summary>
            CREATE = 0x0001,
            /// <summary>
            /// 当窗口正在被销毁时，会发送 WM_DESTROY 消息。在窗口从屏幕上移除后，该消息会发送给正在销毁的窗口的窗口过程。
            /// 此消息首先发送给正在销毁的窗口，然后随着子窗口（如果有）被销毁而发送给这些子窗口。在处理此消息期间，可以假定所有子窗口仍然存在。
            /// /// </summary>
            DESTROY = 0x0002,
            /// <summary>
            /// 窗口移动后会发送 WM_MOVE 消息。
            /// </summary>
            MOVE = 0x0003,
            /// <summary>
            /// 窗口大小发生变化后，WM_SIZE 消息会发送到该窗口。
            /// </summary>
            SIZE = 0x0005,
            /// <summary>
            /// WM_ACTIVATE 消息同时发送给正在激活的窗口和正在停用的窗口。如果这些窗口使用同一个输入队列，则该消息同步发送，首先发送给正在停用的顶层窗口的窗口过程，然后发送给正在激活的顶层窗口的窗口过程。如果这些窗口使用不同的输入队列，则该消息异步发送，因此窗口会立即激活。
            /// </summary>
            ACTIVATE = 0x0006,
            /// <summary>
            /// 窗口获得键盘焦点后，会向其发送 WM_SETFOCUS 消息。
            /// </summary>
            SETFOCUS = 0x0007,
            /// <summary>
            /// 窗口在失去键盘焦点之前，会立即向其发送 WM_KILLFOCUS 消息。
            /// </summary>
            KILLFOCUS = 0x0008,
            /// <summary>
            /// 当应用程序更改窗口的启用状态时，会发送 WM_ENABLE 消息。它发送给启用状态正在更改的窗口。此消息在 EnableWindow 函数返回之前发送，但在窗口的启用状态（WS_DISABLED 样式位）发生更改之后发送。
            /// </summary>
            ENABLE = 0x000A,
            /// <summary>
            /// 应用程序向窗口发送 WM_SETREDRAW 消息，以允许重绘该窗口中的更改或阻止重绘该窗口中的更改。
            /// </summary>
            SETREDRAW = 0x000B,
            /// <summary>
            /// 应用程序发送 WM_SETTEXT 消息来设置窗口的文本。
            /// </summary>
            SETTEXT = 0x000C,
            /// <summary>
            /// 应用程序发送 WM_GETTEXT 消息，将与窗口对应的文本复制到调用方提供的缓冲区中。
            /// </summary>
            GETTEXT = 0x000D,
            /// <summary>
            /// 应用程序发送 WM_GETTEXTLENGTH 消息，以确定与窗口关联的文本长度（以字符为单位）。
            /// </summary>
            GETTEXTLENGTH = 0x000E,
            /// <summary>
            /// 当系统或其他应用程序请求绘制某个应用程序窗口的一部分时，会发送 WM_PAINT 消息。调用 UpdateWindow 或 RedrawWindow 函数时会发送该消息，或者当应用程序使用 GetMessage 或 PeekMessage 函数获取 WM_PAINT 消息时由 DispatchMessage 函数发送。
            /// </summary>
            PAINT = 0x000F,
            /// <summary>
            /// 发送 WM_CLOSE 消息作为窗口或应用程序应终止的信号。
            /// </summary>
            CLOSE = 0x0010,
            /// <summary>
            /// 当用户选择结束会话或应用程序调用某个系统关闭函数时，会发送 WM_QUERYENDSESSION 消息。如果任何应用程序返回零，则会话不会结束。一旦某个应用程序返回零，系统就会立即停止发送 WM_QUERYENDSESSION 消息。
            /// 处理此消息后，系统会发送 WM_ENDSESSION 消息，并将 wParam 参数设置为 WM_QUERYENDSESSION 消息的结果。
            /// </summary>
            QUERYENDSESSION = 0x0011,
            /// <summary>
            /// 当用户请求将窗口恢复到其先前的大小和位置时，会向图标发送 WM_QUERYOPEN 消息。
            /// </summary>
            QUERYOPEN = 0x0013,
            /// <summary>
            /// 在系统处理 WM_QUERYENDSESSION 消息的结果后，会向应用程序发送 WM_ENDSESSION 消息。WM_ENDSESSION 消息通知应用程序会话是否正在结束。
            /// </summary>
            ENDSESSION = 0x0016,
            /// <summary>
            /// WM_QUIT 消息表示请求终止应用程序，在应用程序调用 PostQuitMessage 函数时生成。它会使 GetMessage 函数返回零。
            /// </summary>
            QUIT = 0x0012,
            /// <summary>
            /// 当窗口背景必须被擦除时（例如窗口大小改变时），会发送 WM_ERASEBKGND 消息。发送该消息是为了准备窗口的无效区域以便进行绘制。
            /// </summary>
            ERASEBKGND = 0x0014,
            /// <summary>
            /// 当系统颜色设置发生更改时，此消息会发送到所有顶层窗口。
            /// </summary>
            SYSCOLORCHANGE = 0x0015,
            /// <summary>
            /// 当窗口即将隐藏或显示时，会向该窗口发送 WM_SHOWWINDOW 消息。
            /// </summary>
            SHOWWINDOW = 0x0018,
            /// <summary>
            /// 应用程序在更改 WIN.INI 文件后会向所有顶层窗口发送 WM_WININICHANGE 消息。应用程序使用 SystemParametersInfo 函数更改 WIN.INI 中的设置后，该函数会发送此消息。
            /// 注意  WM_WININICHANGE 消息仅为了与早期版本的系统兼容而提供。应用程序应使用 WM_SETTINGCHANGE 消息。
            /// </summary>
            WININICHANGE = 0x001A,
            /// <summary>
            /// 应用程序在更改 WIN.INI 文件后会向所有顶层窗口发送 WM_WININICHANGE 消息。应用程序使用 SystemParametersInfo 函数更改 WIN.INI 中的设置后，该函数会发送此消息。
            /// 注意  WM_WININICHANGE 消息仅为了与早期版本的系统兼容而提供。应用程序应使用 WM_SETTINGCHANGE 消息。
            /// </summary>
            SETTINGCHANGE = WININICHANGE,
            /// <summary>
            /// 每当用户更改设备模式设置时，WM_DEVMODECHANGE 消息会发送到所有顶层窗口。
            /// </summary>
            DEVMODECHANGE = 0x001B,
            /// <summary>
            /// 当属于其他应用程序的窗口（而非活动窗口）即将被激活时，会发送 WM_ACTIVATEAPP 消息。该消息发送给其窗口正在被激活的应用程序以及其窗口正在被停用的应用程序。
            /// </summary>
            ACTIVATEAPP = 0x001C,
            /// <summary>
            /// 应用程序在更改字体资源池后，会向系统中的所有顶层窗口发送 WM_FONTCHANGE 消息。
            /// </summary>
            FONTCHANGE = 0x001D,
            /// <summary>
            /// 每当系统时间发生更改时发送的消息。
            /// </summary>
            TIMECHANGE = 0x001E,
            /// <summary>
            /// WM_CANCELMODE 消息用于取消某些模式，例如鼠标捕获。例如，当显示对话框或消息框时，系统会向活动窗口发送此消息。某些函数也会显式地向指定窗口发送此消息，无论该窗口是否为活动窗口。例如，EnableWindow 函数在禁用指定窗口时会发送此消息。
            /// </summary>
            CANCELMODE = 0x001F,
            /// <summary>
            /// 如果鼠标使光标在窗口内移动且未捕获鼠标输入，则会向窗口发送 WM_SETCURSOR 消息。
            /// </summary>
            SETCURSOR = 0x0020,
            /// <summary>
            /// 当光标位于非活动窗口中且用户按下鼠标按钮时，会发送 WM_MOUSEACTIVATE 消息。仅当子窗口将其传递给 DefWindowProc 函数时，父窗口才会收到此消息。
            /// </summary>
            MOUSEACTIVATE = 0x0021,
            /// <summary>
            /// 当用户单击窗口的标题栏，或窗口被激活、移动或调整大小时，会向子窗口发送 WM_CHILDACTIVATE 消息。
            /// </summary>
            CHILDACTIVATE = 0x0022,
            /// <summary>
            /// 基于计算机的培训 (CBT) 应用程序发送 WM_QUEUESYNC 消息，以将用户输入消息与通过 WH_JOURNALPLAYBACK Hook 过程发送的其他消息分开。
            /// </summary>
            QUEUESYNC = 0x0023,
            /// <summary>
            /// 当窗口的大小或位置即将改变时，会向窗口发送 WM_GETMINMAXINFO 消息。应用程序可以使用此消息来覆盖窗口默认的最大化大小和位置，或默认的最小或最大跟踪大小。
            /// </summary>
            GETMINMAXINFO = 0x0024,
            /// <summary>
            /// Windows NT 3.51 及更早版本：当要绘制图标时，会向最小化的窗口发送 WM_PAINTICON 消息。较新版本的 Microsoft Windows 不会发送此消息，除非“备注”中所述的异常情况。
            /// </summary>
            PAINTICON = 0x0026,
            /// <summary>
            /// Windows NT 3.51 及更早版本：在绘制图标之前必须填充图标背景时，会向最小化的窗口发送 WM_ICONERASEBKGND 消息。仅当为窗口定义了类图标时，窗口才会收到此消息；否则会发送 WM_ERASEBKGND。较新版本的 Windows 不会发送此消息。
            /// </summary>
            ICONERASEBKGND = 0x0027,
            /// <summary>
            /// WM_NEXTDLGCTL 消息发送到对话框过程，以将键盘焦点设置到对话框中的另一个控件。
            /// </summary>
            NEXTDLGCTL = 0x0028,
            /// <summary>
            /// 每当作业添加到打印管理器队列或从打印管理器队列中移除时，打印管理器会发送 WM_SPOOLERSTATUS 消息。
            /// </summary>
            SPOOLERSTATUS = 0x002A,
            /// <summary>
            /// 当所有者绘制的按钮、组合框、列表框或菜单的视觉外观发生更改时，WM_DRAWITEM 消息会发送到其父窗口。
            /// </summary>
            DRAWITEM = 0x002B,
            /// <summary>
            /// 当创建组合框、列表框、列表视图控件或菜单项时，WM_MEASUREITEM 消息会发送到其所有者窗口。
            /// </summary>
            MEASUREITEM = 0x002C,
            /// <summary>
            /// 当列表框或组合框被销毁，或者项通过 LB_DELETESTRING、LB_RESETCONTENT、CB_DELETESTRING 或 CB_RESETCONTENT 消息被移除时，发送给列表框或组合框的所有者。系统会为每个删除的项发送 WM_DELETEITEM 消息。对于具有非零项数据的任何已删除列表框或组合框项，系统都会发送 WM_DELETEITEM 消息。
            /// </summary>
            DELETEITEM = 0x002D,
            /// <summary>
            /// 由具有 LBS_WANTKEYBOARDINPUT 样式的列表框响应 WM_KEYDOWN 消息发送给其所有者。
            /// </summary>
            VKEYTOITEM = 0x002E,
            /// <summary>
            /// 由具有 LBS_WANTKEYBOARDINPUT 样式的列表框响应 WM_CHAR 消息发送给其所有者。
            /// </summary>
            CHARTOITEM = 0x002F,
            /// <summary>
            /// 应用程序发送 WM_SETFONT 消息以指定控件在绘制文本时要使用的字体。
            /// </summary>
            SETFONT = 0x0030,
            /// <summary>
            /// 应用程序向控件发送 WM_GETFONT 消息，以检索该控件当前绘制文本所用的字体。
            /// </summary>
            GETFONT = 0x0031,
            /// <summary>
            /// 应用程序向窗口发送 WM_SETHOTKEY 消息，以将热键与该窗口关联。当用户按下热键时，系统会激活该窗口。
            /// </summary>
            SETHOTKEY = 0x0032,
            /// <summary>
            /// 应用程序发送 WM_GETHOTKEY 消息以确定与窗口关联的热键。
            /// </summary>
            GETHOTKEY = 0x0033,
            /// <summary>
            /// WM_QUERYDRAGICON 消息发送到最小化（图标化）的窗口。该窗口即将被用户拖动，但没有为其类定义图标。应用程序可以返回图标或光标的句柄。当用户拖动图标时，系统会显示此光标或图标。
            /// </summary>
            QUERYDRAGICON = 0x0037,
            /// <summary>
            /// 系统发送 WM_COMPAREITEM 消息，以确定新项在所有者绘制的组合框或列表框的已排序列表中的相对位置。每当应用程序添加新项时，系统会将此消息发送给使用 CBS_SORT 或 LBS_SORT 样式创建的组合框或列表框的所有者。
            /// </summary>
            COMPAREITEM = 0x0039,
            /// <summary>
            /// Active Accessibility 发送 WM_GETOBJECT 消息，以获取有关服务器应用程序中包含的可访问对象的信息。
            /// 应用程序从不直接发送此消息。它仅由 Active Accessibility 响应 AccessibleObjectFromPoint、AccessibleObjectFromEvent 或 AccessibleObjectFromWindow 调用而发送。但是，服务器应用程序会处理此消息。
            /// </summary>
            GETOBJECT = 0x003D,
            /// <summary>
            /// 当系统检测到在 30 到 60 秒的间隔内，超过 12.5% 的系统时间用于压缩内存时，会向所有顶层窗口发送 WM_COMPACTING 消息。这表明系统内存不足。
            /// </summary>
            COMPACTING = 0x0041,
            /// <summary>
            /// WM_COMMNOTIFY 对于基于 Win32 的应用程序已过时
            /// </summary>
            [Obsolete]
            COMMNOTIFY = 0x0044,
            /// <summary>
            /// 当窗口的大小、位置或 Z 顺序中的位置因调用 SetWindowPos 函数或其他窗口管理函数而即将改变时，会向该窗口发送 WM_WINDOWPOSCHANGING 消息。
            /// </summary>
            WINDOWPOSCHANGING = 0x0046,
            /// <summary>
            /// 当窗口的大小、位置或 Z 顺序中的位置因调用 SetWindowPos 函数或其他窗口管理函数而发生改变后，会向该窗口发送 WM_WINDOWPOSCHANGED 消息。
            /// </summary>
            WINDOWPOSCHANGED = 0x0047,
            /// <summary>
            /// 通知应用程序系统（通常是电池供电的个人计算机）即将进入挂起模式。
            /// 用途：POWERBROADCAST
            /// </summary>
            [Obsolete]
            POWER = 0x0048,
            /// <summary>
            /// 应用程序发送 WM_COPYDATA 消息以将数据传递给另一个应用程序。
            /// </summary>
            COPYDATA = 0x004A,
            /// <summary>
            /// 当用户取消应用程序的日志记录活动时，WM_CANCELJOURNAL 消息会发布到应用程序。该消息使用 NULL 窗口句柄发布。
            /// </summary>
            CANCELJOURNAL = 0x004B,
            /// <summary>
            /// 当事件发生或控件需要某些信息时，由公共控件发送到其父窗口。
            /// </summary>
            NOTIFY = 0x004E,
            /// <summary>
            /// 当用户选择新的输入语言时（无论是通过热键（在“键盘”控制面板应用程序中指定）还是通过系统任务栏上的指示器），WM_INPUTLANGCHANGEREQUEST 消息会发布到具有焦点的窗口。应用程序可以通过将消息传递给 DefWindowProc 函数来接受更改，或者通过立即返回来拒绝更改（并阻止其发生）。
            /// </summary>
            INPUTLANGCHANGEREQUEST = 0x0050,
            /// <summary>
            /// 在应用程序的输入语言更改后，WM_INPUTLANGCHANGE 消息会发送到最顶层受影响的窗口。你应进行任何特定于应用程序的设置，并将消息传递给 DefWindowProc 函数，该函数会将消息传递给所有一级子窗口。这些子窗口可以将消息传递给 DefWindowProc，使其将消息传递给它们的子窗口，依此类推。
            /// </summary>
            INPUTLANGCHANGE = 0x0051,
            /// <summary>
            /// 发送给已使用 Microsoft Windows 帮助启动培训卡的应用程序。当用户单击可编写按钮时，该消息通知应用程序。应用程序通过在调用 WinHelp 函数时指定 HELP_TCARD 命令来启动培训卡。
            /// </summary>
            TCARD = 0x0052,
            /// <summary>
            /// 指示用户按下了 F1 键。如果按下 F1 时菜单处于活动状态，则 WM_HELP 会发送到与该菜单关联的窗口；否则，WM_HELP 会发送到具有键盘焦点的窗口。如果没有窗口具有键盘焦点，则 WM_HELP 会发送到当前活动窗口。
            /// </summary>
            HELP = 0x0053,
            /// <summary>
            /// 在用户登录或注销后，WM_USERCHANGED 消息会发送到所有窗口。当用户登录或注销时，系统会更新用户特定的设置。系统在更新设置后会立即发送此消息。
            /// </summary>
            USERCHANGED = 0x0054,
            /// <summary>
            /// 确定窗口在 WM_NOTIFY 通知消息中是接受 ANSI 还是 Unicode 结构。WM_NOTIFYFORMAT 消息从公共控件发送到其父窗口，并从父窗口发送到公共控件。
            /// </summary>
            NOTIFYFORMAT = 0x0055,
            /// <summary>
            /// WM_CONTEXTMENU 消息通知窗口用户在窗口中单击了鼠标右键（右键单击）。
            /// </summary>
            CONTEXTMENU = 0x007B,
            /// <summary>
            /// 当 SetWindowLong 函数即将更改窗口的一个或多个样式时，会向窗口发送 WM_STYLECHANGING 消息。
            /// </summary>
            STYLECHANGING = 0x007C,
            /// <summary>
            /// SetWindowLong 函数更改窗口的一个或多个样式后，会向窗口发送 WM_STYLECHANGED 消息
            /// </summary>
            STYLECHANGED = 0x007D,
            /// <summary>
            /// 当显示分辨率发生变化时，WM_DISPLAYCHANGE 消息会发送到所有窗口。
            /// </summary>
            DISPLAYCHANGE = 0x007E,
            /// <summary>
            /// WM_GETICON 消息发送到窗口，以检索与窗口关联的大图标或小图标的句柄。系统在 ALT+TAB 对话框中显示大图标，在窗口标题栏中显示小图标。
            /// </summary>
            GETICON = 0x007F,
            /// <summary>
            /// 应用程序发送 WM_SETICON 消息，以将新的大图标或小图标与窗口关联。系统在 ALT+TAB 对话框中显示大图标，在窗口标题栏中显示小图标。
            /// </summary>
            SETICON = 0x0080,
            /// <summary>
            /// 首次创建窗口时，WM_NCCREATE 消息在 WM_CREATE 消息之前发送。
            /// </summary>
            NCCREATE = 0x0081,
            /// <summary>
            /// WM_NCDESTROY 消息通知窗口其非客户区正在被销毁。DestroyWindow 函数在 WM_DESTROY 消息之后向窗口发送 WM_NCDESTROY 消息。WM_DESTROY 用于释放与窗口关联的已分配内存对象。
            /// WM_NCDESTROY 消息在子窗口被销毁后发送。相反，WM_DESTROY 在子窗口被销毁之前发送。
            /// </summary>
            NCDESTROY = 0x0082,
            /// <summary>
            /// 当必须计算窗口客户区的大小和位置时，会发送 WM_NCCALCSIZE 消息。通过处理此消息，应用程序可以在窗口大小或位置改变时控制窗口客户区的内容。
            /// </summary>
            NCCALCSIZE = 0x0083,
            /// <summary>
            /// 当光标移动，或按下或释放鼠标按钮时，WM_NCHITTEST 消息会发送到窗口。如果未捕获鼠标，则该消息发送到光标下方的窗口。否则，该消息发送到已捕获鼠标的窗口。
            /// </summary>
            NCHITTEST = 0x0084,
            /// <summary>
            /// 当窗口的边框必须被绘制时，会向窗口发送 WM_NCPAINT 消息。
            /// </summary>
            NCPAINT = 0x0085,
            /// <summary>
            /// 当窗口的非客户区需要更改以指示活动或非活动状态时，会向窗口发送 WM_NCACTIVATE 消息。
            /// </summary>
            NCACTIVATE = 0x0086,
            /// <summary>
            /// WM_GETDLGCODE 消息发送到与控件关联的窗口过程。默认情况下，系统处理控件的所有键盘输入；系统会将某些类型的键盘输入解释为对话框导航键。要覆盖此默认行为，控件可以响应 WM_GETDLGCODE 消息，以指示它希望自己处理的输入类型。
            /// </summary>
            GETDLGCODE = 0x0087,
            /// <summary>
            /// WM_SYNCPAINT 消息用于同步绘制，同时避免链接独立的 GUI 线程。
            /// </summary>
            SYNCPAINT = 0x0088,
            /// <summary>
            /// 当光标在窗口的非客户区内移动时，WM_NCMOUSEMOVE 消息会发布到窗口。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCMOUSEMOVE = 0x00A0,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户按下鼠标左键，会发布 WM_NCLBUTTONDOWN 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCLBUTTONDOWN = 0x00A1,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户释放鼠标左键，会发布 WM_NCLBUTTONUP 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCLBUTTONUP = 0x00A2,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户双击鼠标左键，会发布 WM_NCLBUTTONDBLCLK 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCLBUTTONDBLCLK = 0x00A3,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户按下鼠标右键，会发布 WM_NCRBUTTONDOWN 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCRBUTTONDOWN = 0x00A4,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户释放鼠标右键，会发布 WM_NCRBUTTONUP 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCRBUTTONUP = 0x00A5,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户双击鼠标右键，会发布 WM_NCRBUTTONDBLCLK 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCRBUTTONDBLCLK = 0x00A6,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户按下鼠标中键，会发布 WM_NCMBUTTONDOWN 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCMBUTTONDOWN = 0x00A7,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户释放鼠标中键，会发布 WM_NCMBUTTONUP 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCMBUTTONUP = 0x00A8,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户双击鼠标中键，会发布 WM_NCMBUTTONDBLCLK 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCMBUTTONDBLCLK = 0x00A9,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户按下第一个或第二个 X 按钮，会发布 WM_NCXBUTTONDOWN 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCXBUTTONDOWN = 0x00AB,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户释放第一个或第二个 X 按钮，会发布 WM_NCXBUTTONUP 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCXBUTTONUP = 0x00AC,
            /// <summary>
            /// 当光标位于窗口的非客户区内时用户双击第一个或第二个 X 按钮，会发布 WM_NCXBUTTONDBLCLK 消息。此消息发布到包含光标的窗口。如果窗口已捕获鼠标，则不会发布此消息。
            /// </summary>
            NCXBUTTONDBLCLK = 0x00AD,
            /// <summary>
            /// WM_INPUT_DEVICE_CHANGE 消息发送到已注册接收原始输入的窗口。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            INPUT_DEVICE_CHANGE = 0x00FE,
            /// <summary>
            /// WM_INPUT 消息发送到正在获取原始输入的窗口。
            /// </summary>
            INPUT = 0x00FF,
            /// <summary>
            /// 此消息用于筛选键盘消息。
            /// </summary>
            KEYFIRST = 0x0100,
            /// <summary>
            /// 当按下非系统键时，WM_KEYDOWN 消息会发布到具有键盘焦点的窗口。非系统键是在未按下 ALT 键时按下的键。
            /// </summary>
            KEYDOWN = 0x0100,
            /// <summary>
            /// 当释放非系统键时，WM_KEYUP 消息会发布到具有键盘焦点的窗口。非系统键是在未按下 ALT 键时按下的键，或窗口具有键盘焦点时按下的键盘按键。
            /// </summary>
            KEYUP = 0x0101,
            /// <summary>
            /// 当 WM_KEYDOWN 消息由 TranslateMessage 函数转换时，WM_CHAR 消息会发布到具有键盘焦点的窗口。WM_CHAR 消息包含所按下按键的字符代码。
            /// </summary>
            CHAR = 0x0102,
            /// <summary>
            /// 当 WM_KEYUP 消息由 TranslateMessage 函数转换时，WM_DEADCHAR 消息会发布到具有键盘焦点的窗口。WM_DEADCHAR 指定由死键生成的字符代码。死键是生成字符（例如变音符号（双点））的键，该字符与另一个字符组合形成复合字符。例如，字符 Ö（带变音符号的 O）是通过先键入变音符号字符的死键，然后键入 O 键生成的。
            /// </summary>
            DEADCHAR = 0x0103,
            /// <summary>
            /// 当用户按下 F10 键（激活菜单栏）或按住 ALT 键然后按下另一个键时，WM_SYSKEYDOWN 消息会发布到具有键盘焦点的窗口。当当前没有窗口具有键盘焦点时也会发生此情况；此时，WM_SYSKEYDOWN 消息会发送到活动窗口。接收此消息的窗口可以通过检查 lParam 参数中的上下文代码来区分这两种情况。
            /// </summary>
            SYSKEYDOWN = 0x0104,
            /// <summary>
            /// 当用户释放按住 ALT 键时按下的键时，WM_SYSKEYUP 消息会发布到具有键盘焦点的窗口。当当前没有窗口具有键盘焦点时也会发生此情况；此时，WM_SYSKEYUP 消息会发送到活动窗口。接收此消息的窗口可以通过检查 lParam 参数中的上下文代码来区分这两种情况。
            /// </summary>
            SYSKEYUP = 0x0105,
            /// <summary>
            /// 当 WM_SYSKEYDOWN 消息由 TranslateMessage 函数转换时，WM_SYSCHAR 消息会发布到具有键盘焦点的窗口。它指定系统字符键的字符代码，即按住 ALT 键时按下的字符键。
            /// </summary>
            SYSCHAR = 0x0106,
            /// <summary>
            /// 当 WM_SYSKEYDOWN 消息由 TranslateMessage 函数转换时，WM_SYSDEADCHAR 消息会发送到具有键盘焦点的窗口。WM_SYSDEADCHAR 指定系统死键的字符代码，即在按住 ALT 键时按下的死键。
            /// </summary>
            SYSDEADCHAR = 0x0107,
            /// <summary>
            /// 当 WM_KEYDOWN 消息由 TranslateMessage 函数转换时，WM_UNICHAR 消息会发布到具有键盘焦点的窗口。WM_UNICHAR 消息包含所按下按键的字符代码。
            /// WM_UNICHAR 消息等效于 WM_CHAR，但它使用 Unicode 转换格式 (UTF)-32，而 WM_CHAR 使用 UTF-16。它旨在向 ANSI 窗口发送或发布 Unicode 字符，并且可以处理 Unicode 增补平面字符。
            /// </summary>
            UNICHAR = 0x0109,
            /// <summary>
            /// 此消息用于筛选键盘消息。
            /// </summary>
            KEYLAST = 0x0108,
            /// <summary>
            /// 在按键导致 IME 生成组合字符串之前立即发送。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_STARTCOMPOSITION = 0x010D,
            /// <summary>
            /// 当 IME 结束组合时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_ENDCOMPOSITION = 0x010E,
            /// <summary>
            /// 当按键导致 IME 更改组合状态时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_COMPOSITION = 0x010F,
            IME_KEYLAST = 0x010F,
            /// <summary>
            /// WM_INITDIALOG 消息在对话框显示之前立即发送到对话框过程。对话框过程通常使用此消息初始化控件，并执行任何其他影响对话框外观的初始化任务。
            /// </summary>
            INITDIALOG = 0x0110,
            /// <summary>
            /// 当用户从菜单中选择命令项、控件向其父窗口发送通知消息，或转换快捷键击键时，会发送 WM_COMMAND 消息。
            /// </summary>
            COMMAND = 0x0111,
            /// <summary>
            /// 当用户从“窗口”菜单中选择命令，单击最大化按钮、最小化按钮、还原按钮、关闭按钮，或移动窗体时，窗口会收到此消息。你可以通过筛选掉此消息来阻止窗体移动。
            /// </summary>
            SYSCOMMAND = 0x0112,
            /// <summary>
            /// 当计时器到期时，WM_TIMER 消息会发布到安装该计时器的线程的消息队列。该消息由 GetMessage 或 PeekMessage 函数发布。
            /// </summary>
            TIMER = 0x0113,
            /// <summary>
            /// 当窗口的标准水平滚动条中发生滚动事件时，会向该窗口发送 WM_HSCROLL 消息。当水平滚动条控件中发生滚动事件时，此消息也会发送给该控件的所有者。
            /// </summary>
            HSCROLL = 0x0114,
            /// <summary>
            /// 当窗口的标准垂直滚动条中发生滚动事件时，会向该窗口发送 WM_VSCROLL 消息。当垂直滚动条控件中发生滚动事件时，此消息也会发送给该控件的所有者。
            /// </summary>
            VSCROLL = 0x0115,
            /// <summary>
            /// 当菜单即将变为活动状态时，会发送 WM_INITMENU 消息。当用户单击菜单栏上的项或按下菜单键时会发生此情况。这允许应用程序在菜单显示之前修改它。
            /// </summary>
            INITMENU = 0x0116,
            /// <summary>
            /// 当下拉菜单或子菜单即将变为活动状态时，会发送 WM_INITMENUPOPUP 消息。这允许应用程序在菜单显示之前修改菜单，而无需更改整个菜单。
            /// </summary>
            INITMENUPOPUP = 0x0117,
            /// <summary>
            /// 当用户选择菜单项时，WM_MENUSELECT 消息会发送到菜单的所有者窗口。
            /// </summary>
            MENUSELECT = 0x011F,
            /// <summary>
            /// 当菜单处于活动状态且用户按下不对应任何助记键或加速键的键时，会发送 WM_MENUCHAR 消息。此消息发送到拥有该菜单的窗口。
            /// </summary>
            MENUCHAR = 0x0120,
            /// <summary>
            /// 当模态对话框或菜单进入空闲状态时，WM_ENTERIDLE 消息会发送到其所有者窗口。模态对话框或菜单在处理完一条或多条先前的消息后，其队列中没有消息等待时，即进入空闲状态。
            /// </summary>
            ENTERIDLE = 0x0121,
            /// <summary>
            /// 当光标位于菜单项上时用户释放鼠标右键，会发送 WM_MENURBUTTONUP 消息。
            /// </summary>
            MENURBUTTONUP = 0x0122,
            /// <summary>
            /// 当用户拖动菜单项时，WM_MENUDRAG 消息会发送到拖放菜单的所有者。
            /// </summary>
            MENUDRAG = 0x0123,
            /// <summary>
            /// 当鼠标光标进入菜单项或从该项中心移动到该项顶部或底部时，WM_MENUGETOBJECT 消息会发送到拖放菜单的所有者。
            /// </summary>
            MENUGETOBJECT = 0x0124,
            /// <summary>
            /// 当下拉菜单或子菜单已被销毁时，会发送 WM_UNINITMENUPOPUP 消息。
            /// </summary>
            UNINITMENUPOPUP = 0x0125,
            /// <summary>
            /// 当用户从菜单中进行选择时，会发送 WM_MENUCOMMAND 消息。
            /// </summary>
            MENUCOMMAND = 0x0126,
            /// <summary>
            /// 应用程序发送 WM_CHANGEUISTATE 消息以指示用户界面 (UI) 状态应发生更改。
            /// </summary>
            CHANGEUISTATE = 0x0127,
            /// <summary>
            /// 应用程序发送 WM_UPDATEUISTATE 消息，以更改指定窗口及其所有子窗口的用户界面 (UI) 状态。
            /// </summary>
            UPDATEUISTATE = 0x0128,
            /// <summary>
            /// 应用程序发送 WM_QUERYUISTATE 消息以检索窗口的用户界面 (UI) 状态。
            /// </summary>
            QUERYUISTATE = 0x0129,
            /// <summary>
            /// 在 Windows 绘制消息框之前，WM_CTLCOLORMSGBOX 消息会发送到消息框的所有者窗口。通过响应此消息，所有者窗口可以使用给定的显示设备上下文句柄设置消息框的文本和背景颜色。
            /// </summary>
            CTLCOLORMSGBOX = 0x0132,
            /// <summary>
            /// 非只读或非禁用的编辑控件在即将绘制时，会向其父窗口发送 WM_CTLCOLOREDIT 消息。通过响应此消息，父窗口可以使用指定的设备上下文句柄设置编辑控件的文本和背景颜色。
            /// </summary>
            CTLCOLOREDIT = 0x0133,
            /// <summary>
            /// 在系统绘制列表框之前发送到列表框的父窗口。通过响应此消息，父窗口可以使用指定的显示设备上下文句柄设置列表框的文本和背景颜色。
            /// </summary>
            CTLCOLORLISTBOX = 0x0134,
            /// <summary>
            /// 在绘制按钮之前，WM_CTLCOLORBTN 消息会发送到按钮的父窗口。父窗口可以更改按钮的文本和背景颜色。但是，只有所有者绘制的按钮会响应父窗口对此消息的处理。
            /// </summary>
            CTLCOLORBTN = 0x0135,
            /// <summary>
            /// 在系统绘制对话框之前，WM_CTLCOLORDLG 消息会发送到对话框。通过响应此消息，对话框可以使用指定的显示设备上下文句柄设置其文本和背景颜色。
            /// </summary>
            CTLCOLORDLG = 0x0136,
            /// <summary>
            /// 当滚动条控件即将绘制时，WM_CTLCOLORSCROLLBAR 消息会发送到其父窗口。通过响应此消息，父窗口可以使用显示上下文句柄设置滚动条控件的背景颜色。
            /// </summary>
            CTLCOLORSCROLLBAR = 0x0137,
            /// <summary>
            /// 静态控件或只读或禁用的编辑控件在即将绘制时，会向其父窗口发送 WM_CTLCOLORSTATIC 消息。通过响应此消息，父窗口可以使用指定的设备上下文句柄设置静态控件的文本和背景颜色。
            /// </summary>
            CTLCOLORSTATIC = 0x0138,
            /// <summary>
            /// 使用 WM_MOUSEFIRST 指定第一个鼠标消息。与 PeekMessage() 函数一起使用。
            /// </summary>
            MOUSEFIRST = 0x0200,
            /// <summary>
            /// 当光标移动时，WM_MOUSEMOVE 消息会发布到窗口。如果未捕获鼠标，则该消息发布到包含光标的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            MOUSEMOVE = 0x0200,
            /// <summary>
            /// 当光标位于窗口客户区内时用户按下鼠标左键，会发布 WM_LBUTTONDOWN 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            LBUTTONDOWN = 0x0201,
            /// <summary>
            /// 当光标位于窗口客户区内时用户释放鼠标左键，会发布 WM_LBUTTONUP 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            LBUTTONUP = 0x0202,
            /// <summary>
            /// 当光标位于窗口客户区内时用户双击鼠标左键，会发布 WM_LBUTTONDBLCLK 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            LBUTTONDBLCLK = 0x0203,
            /// <summary>
            /// 当光标位于窗口客户区内时用户按下鼠标右键，会发布 WM_RBUTTONDOWN 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            RBUTTONDOWN = 0x0204,
            /// <summary>
            /// 当光标位于窗口客户区内时用户释放鼠标右键，会发布 WM_RBUTTONUP 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            RBUTTONUP = 0x0205,
            /// <summary>
            /// 当光标位于窗口客户区内时用户双击鼠标右键，会发布 WM_RBUTTONDBLCLK 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            RBUTTONDBLCLK = 0x0206,
            /// <summary>
            /// 当光标位于窗口客户区内时用户按下鼠标中键，会发布 WM_MBUTTONDOWN 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            MBUTTONDOWN = 0x0207,
            /// <summary>
            /// 当光标位于窗口客户区内时用户释放鼠标中键，会发布 WM_MBUTTONUP 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            MBUTTONUP = 0x0208,
            /// <summary>
            /// 当光标位于窗口客户区内时用户双击鼠标中键，会发布 WM_MBUTTONDBLCLK 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            MBUTTONDBLCLK = 0x0209,
            /// <summary>
            /// 当鼠标滚轮旋转时，WM_MOUSEWHEEL 消息会发送到焦点窗口。DefWindowProc 函数会将该消息传播到窗口的父窗口。此消息不应进行内部转发，因为 DefWindowProc 会将其沿父窗口链向上传播，直到找到处理它的窗口。
            /// </summary>
            MOUSEWHEEL = 0x020A,
            /// <summary>
            /// 当光标位于窗口客户区内时用户按下第一个或第二个 X 按钮，会发布 WM_XBUTTONDOWN 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            XBUTTONDOWN = 0x020B,
            /// <summary>
            /// 当光标位于窗口客户区内时用户释放第一个或第二个 X 按钮，会发布 WM_XBUTTONUP 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            XBUTTONUP = 0x020C,
            /// <summary>
            /// 当光标位于窗口客户区内时用户双击第一个或第二个 X 按钮，会发布 WM_XBUTTONDBLCLK 消息。如果未捕获鼠标，则该消息发布到光标下方的窗口。否则，该消息发布到已捕获鼠标的窗口。
            /// </summary>
            XBUTTONDBLCLK = 0x020D,
            /// <summary>
            /// 当鼠标的水平滚轮倾斜或旋转时，WM_MOUSEHWHEEL 消息会发送到焦点窗口。DefWindowProc 函数会将该消息传播到窗口的父窗口。此消息不应进行内部转发，因为 DefWindowProc 会将其沿父窗口链向上传播，直到找到处理它的窗口。
            /// </summary>
            MOUSEHWHEEL = 0x020E,
            /// <summary>
            /// 使用 WM_MOUSELAST 指定最后一个鼠标消息。与 PeekMessage() 函数一起使用。
            /// </summary>
            MOUSELAST = 0x020E,
            /// <summary>
            /// 当子窗口被创建或销毁时，或当光标位于子窗口上方时用户单击鼠标按钮时，WM_PARENTNOTIFY 消息会发送到子窗口的父窗口。当子窗口正在创建时，系统会在创建该窗口的 CreateWindow 或 CreateWindowEx 函数返回之前立即发送 WM_PARENTNOTIFY。当子窗口正在销毁时，系统会在执行任何销毁窗口的处理之前发送该消息。
            /// </summary>
            PARENTNOTIFY = 0x0210,
            /// <summary>
            /// WM_ENTERMENULOOP 消息通知应用程序的主窗口过程已进入菜单模态循环。
            /// </summary>
            ENTERMENULOOP = 0x0211,
            /// <summary>
            /// WM_EXITMENULOOP 消息通知应用程序的主窗口过程已退出菜单模态循环。
            /// </summary>
            EXITMENULOOP = 0x0212,
            /// <summary>
            /// 当使用右箭头键或左箭头键在菜单栏和系统菜单之间切换时，WM_NEXTMENU 消息会发送到应用程序。
            /// </summary>
            NEXTMENU = 0x0213,
            /// <summary>
            /// 用户正在调整窗口大小时，WM_SIZING 消息会发送到该窗口。通过处理此消息，应用程序可以监视拖动矩形的大小和位置，并在需要时更改其大小或位置。
            /// </summary>
            SIZING = 0x0214,
            /// <summary>
            /// WM_CAPTURECHANGED 消息发送到正在失去鼠标捕获的窗口。
            /// </summary>
            CAPTURECHANGED = 0x0215,
            /// <summary>
            /// 用户正在移动窗口时，WM_MOVING 消息会发送到该窗口。通过处理此消息，应用程序可以监视拖动矩形的位置，并在需要时更改其位置。
            /// </summary>
            MOVING = 0x0216,
            /// <summary>
            /// 通知应用程序已发生电源管理事件。
            /// </summary>
            POWERBROADCAST = 0x0218,
            /// <summary>
            /// 通知应用程序设备或计算机的硬件配置发生更改。
            /// </summary>
            DEVICECHANGE = 0x0219,
            /// <summary>
            /// 应用程序发送 WM_MDICREATE 消息到多文档界面 (MDI) 客户窗口，以创建 MDI 子窗口。
            /// </summary>
            MDICREATE = 0x0220,
            /// <summary>
            /// 应用程序发送 WM_MDIDESTROY 消息到多文档界面 (MDI) 客户窗口，以关闭 MDI 子窗口。
            /// </summary>
            MDIDESTROY = 0x0221,
            /// <summary>
            /// 应用程序发送 WM_MDIACTIVATE 消息到多文档界面 (MDI) 客户窗口，指示客户窗口激活另一个 MDI 子窗口。
            /// </summary>
            MDIACTIVATE = 0x0222,
            /// <summary>
            /// 应用程序发送 WM_MDIRESTORE 消息到多文档界面 (MDI) 客户窗口，以将 MDI 子窗口从最大化或最小化大小还原。
            /// </summary>
            MDIRESTORE = 0x0223,
            /// <summary>
            /// 应用程序发送 WM_MDINEXT 消息到多文档界面 (MDI) 客户窗口，以激活下一个或上一个子窗口。
            /// </summary>
            MDINEXT = 0x0224,
            /// <summary>
            /// 应用程序发送 WM_MDIMAXIMIZE 消息到多文档界面 (MDI) 客户窗口，以最大化 MDI 子窗口。系统会调整子窗口的大小，使其客户区填满客户窗口。系统将子窗口的窗口菜单图标置于框架窗口菜单栏的最右侧位置，并将子窗口的还原图标置于最左侧位置。系统还会将子窗口的标题栏文本追加到框架窗口的标题栏文本之后。
            /// </summary>
            MDIMAXIMIZE = 0x0225,
            /// <summary>
            /// 应用程序发送 WM_MDITILE 消息到多文档界面 (MDI) 客户窗口，以平铺格式排列其所有 MDI 子窗口。
            /// </summary>
            MDITILE = 0x0226,
            /// <summary>
            /// 应用程序发送 WM_MDICASCADE 消息到多文档界面 (MDI) 客户窗口，以层叠格式排列其所有子窗口。
            /// </summary>
            MDICASCADE = 0x0227,
            /// <summary>
            /// 应用程序发送 WM_MDIICONARRANGE 消息到多文档界面 (MDI) 客户窗口，以排列所有最小化的 MDI 子窗口。它不会影响未最小化的子窗口。
            /// </summary>
            MDIICONARRANGE = 0x0228,
            /// <summary>
            /// 应用程序发送 WM_MDIGETACTIVE 消息到多文档界面 (MDI) 客户窗口，以检索活动 MDI 子窗口的句柄。
            /// </summary>
            MDIGETACTIVE = 0x0229,
            /// <summary>
            /// 应用程序发送 WM_MDISETMENU 消息到多文档界面 (MDI) 客户窗口，以替换 MDI 框架窗口的整个菜单、替换框架窗口的窗口菜单，或两者兼有。
            /// </summary>
            MDISETMENU = 0x0230,
            /// <summary>
            /// 窗口进入移动或调整大小的模态循环后，会向其发送一次 WM_ENTERSIZEMOVE 消息。当用户单击窗口的标题栏或调整大小边框，或窗口将 WM_SYSCOMMAND 消息传递给 DefWindowProc 函数且该消息的 wParam 参数指定 SC_MOVE 或 SC_SIZE 值时，窗口进入移动或调整大小的模态循环。当 DefWindowProc 返回时，操作完成。
            /// 无论是否启用了拖动完整窗口，系统都会发送 WM_ENTERSIZEMOVE 消息。
            /// </summary>
            ENTERSIZEMOVE = 0x0231,
            /// <summary>
            /// 窗口退出移动或调整大小的模态循环后，会向其发送一次 WM_EXITSIZEMOVE 消息。当用户单击窗口的标题栏或调整大小边框，或窗口将 WM_SYSCOMMAND 消息传递给 DefWindowProc 函数且该消息的 wParam 参数指定 SC_MOVE 或 SC_SIZE 值时，窗口进入移动或调整大小的模态循环。当 DefWindowProc 返回时，操作完成。
            /// </summary>
            EXITSIZEMOVE = 0x0232,
            /// <summary>
            /// 当用户将文件放到已注册为拖放文件接收者的应用程序窗口上时发送。
            /// </summary>
            DROPFILES = 0x0233,
            /// <summary>
            /// 应用程序发送 WM_MDIREFRESHMENU 消息到多文档界面 (MDI) 客户窗口，以刷新 MDI 框架窗口的窗口菜单。
            /// </summary>
            MDIREFRESHMENU = 0x0234,
            /// <summary>
            /// 当窗口被激活时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_SETCONTEXT = 0x0281,
            /// <summary>
            /// 发送到应用程序，以通知其 IME 窗口的更改。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_NOTIFY = 0x0282,
            /// <summary>
            /// 由应用程序发送，指示 IME 窗口执行请求的命令。应用程序使用此消息来控制其创建的 IME 窗口。要发送此消息，应用程序使用以下参数调用 SendMessage 函数。
            /// </summary>
            IME_CONTROL = 0x0283,
            /// <summary>
            /// 当 IME 窗口找不到空间来扩展组合窗口区域时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_COMPOSITIONFULL = 0x0284,
            /// <summary>
            /// 当操作系统即将更改当前 IME 时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_SELECT = 0x0285,
            /// <summary>
            /// 当 IME 获取转换结果的字符时发送到应用程序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_CHAR = 0x0286,
            /// <summary>
            /// 发送到应用程序以提供命令和请求信息。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_REQUEST = 0x0288,
            /// <summary>
            /// 由 IME 发送到应用程序，以通知应用程序按键并保持消息顺序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_KEYDOWN = 0x0290,
            /// <summary>
            /// 由 IME 发送到应用程序，以通知应用程序释放按键并保持消息顺序。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            IME_KEYUP = 0x0291,
            /// <summary>
            /// 当光标在窗口客户区上方悬停先前调用 TrackMouseEvent 时指定的时间段后，WM_MOUSEHOVER 消息会发布到该窗口。
            /// </summary>
            MOUSEHOVER = 0x02A1,
            /// <summary>
            /// 当光标离开先前调用 TrackMouseEvent 时指定的窗口客户区后，WM_MOUSELEAVE 消息会发布到该窗口。
            /// </summary>
            MOUSELEAVE = 0x02A3,
            /// <summary>
            /// 当光标在窗口非客户区上方悬停先前调用 TrackMouseEvent 时指定的时间段后，WM_NCMOUSEHOVER 消息会发布到该窗口。
            /// </summary>
            NCMOUSEHOVER = 0x02A0,
            /// <summary>
            /// 当光标离开先前调用 TrackMouseEvent 时指定的窗口非客户区后，WM_NCMOUSELEAVE 消息会发布到该窗口。
            /// </summary>
            NCMOUSELEAVE = 0x02A2,
            /// <summary>
            /// WM_WTSSESSION_CHANGE 消息通知应用程序会话状态的更改。
            /// </summary>
            WTSSESSION_CHANGE = 0x02B1,
            TABLET_FIRST = 0x02c0,
            TABLET_LAST = 0x02df,
            /// <summary>
            /// 应用程序向编辑控件或组合框发送 WM_CUT 消息，以删除（剪切）编辑控件中的当前选择（如果有），并将删除的文本以 CF_TEXT 格式复制到剪贴板。
            /// </summary>
            CUT = 0x0300,
            /// <summary>
            /// 应用程序向编辑控件或组合框发送 WM_COPY 消息，以将当前选择以 CF_TEXT 格式复制到剪贴板。
            /// </summary>
            COPY = 0x0301,
            /// <summary>
            /// 应用程序向编辑控件或组合框发送 WM_PASTE 消息，以将剪贴板的当前内容复制到编辑控件中的当前插入符位置。仅当剪贴板包含 CF_TEXT 格式的数据时才会插入数据。
            /// </summary>
            PASTE = 0x0302,
            /// <summary>
            /// 应用程序向编辑控件或组合框发送 WM_CLEAR 消息，以从编辑控件中删除（清除）当前选择（如果有）。
            /// </summary>
            CLEAR = 0x0303,
            /// <summary>
            /// 应用程序向编辑控件发送 WM_UNDO 消息以撤销上次操作。当此消息发送到编辑控件时，先前删除的文本会被恢复，或先前添加的文本会被删除。
            /// </summary>
            UNDO = 0x0304,
            /// <summary>
            /// 如果剪贴板所有者延迟呈现特定剪贴板格式，且应用程序已请求该格式的数据，则 WM_RENDERFORMAT 消息会发送到剪贴板所有者。剪贴板所有者必须呈现指定格式的数据，并通过调用 SetClipboardData 函数将其放到剪贴板上。
            /// </summary>
            RENDERFORMAT = 0x0305,
            /// <summary>
            /// 如果剪贴板所有者延迟呈现一种或多种剪贴板格式，则 WM_RENDERALLFORMATS 消息会在其被销毁之前发送到剪贴板所有者。为了使剪贴板内容对其他应用程序保持可用，剪贴板所有者必须呈现其能够生成的所有格式的数据，并通过调用 SetClipboardData 函数将数据放到剪贴板上。
            /// </summary>
            RENDERALLFORMATS = 0x0306,
            /// <summary>
            /// 当调用 EmptyClipboard 函数清空剪贴板时，WM_DESTROYCLIPBOARD 消息会发送到剪贴板所有者。
            /// </summary>
            DESTROYCLIPBOARD = 0x0307,
            /// <summary>
            /// 当剪贴板内容更改时，WM_DRAWCLIPBOARD 消息会发送到剪贴板查看器链中的第一个窗口。这使剪贴板查看器窗口能够显示剪贴板的新内容。
            /// </summary>
            DRAWCLIPBOARD = 0x0308,
            /// <summary>
            /// 当剪贴板包含 CF_OWNERDISPLAY 格式的数据且剪贴板查看器的客户区需要重绘时，剪贴板查看器窗口会向剪贴板所有者发送 WM_PAINTCLIPBOARD 消息。
            /// </summary>
            PAINTCLIPBOARD = 0x0309,
            /// <summary>
            /// 当剪贴板包含 CF_OWNERDISPLAY 格式的数据且剪贴板查看器的垂直滚动条中发生事件时，剪贴板查看器窗口会向剪贴板所有者发送 WM_VSCROLLCLIPBOARD 消息。所有者应滚动剪贴板图像并更新滚动条的值。
            /// </summary>
            VSCROLLCLIPBOARD = 0x030A,
            /// <summary>
            /// 当剪贴板包含 CF_OWNERDISPLAY 格式的数据且剪贴板查看器的客户区大小发生变化时，剪贴板查看器窗口会向剪贴板所有者发送 WM_SIZECLIPBOARD 消息。
            /// </summary>
            SIZECLIPBOARD = 0x030B,
            /// <summary>
            /// 剪贴板查看器窗口向剪贴板所有者发送 WM_ASKCBFORMATNAME 消息，以请求 CF_OWNERDISPLAY 剪贴板格式的名称。
            /// </summary>
            ASKCBFORMATNAME = 0x030C,
            /// <summary>
            /// 当窗口正从剪贴板查看器链中移除时，WM_CHANGECBCHAIN 消息会发送到该链中的第一个窗口。
            /// </summary>
            CHANGECBCHAIN = 0x030D,
            /// <summary>
            /// 剪贴板查看器窗口向剪贴板所有者发送 WM_HSCROLLCLIPBOARD 消息。当剪贴板包含 CF_OWNERDISPLAY 格式的数据且剪贴板查看器的水平滚动条中发生事件时会发生此情况。所有者应滚动剪贴板图像并更新滚动条的值。
            /// </summary>
            HSCROLLCLIPBOARD = 0x030E,
            /// <summary>
            /// 此消息通知窗口它即将接收键盘焦点，使窗口有机会在接收焦点时实现其逻辑调色板。
            /// </summary>
            QUERYNEWPALETTE = 0x030F,
            /// <summary>
            /// WM_PALETTEISCHANGING 消息通知应用程序某个应用程序即将实现其逻辑调色板。
            /// </summary>
            PALETTEISCHANGING = 0x0310,
            /// <summary>
            /// 当具有键盘焦点的窗口实现其逻辑调色板后，操作系统会向所有顶层窗口和重叠窗口发送此消息。
            /// 此消息使没有键盘焦点的窗口能够实现其逻辑调色板并更新其客户区。
            /// </summary>
            PALETTECHANGED = 0x0311,
            /// <summary>
            /// 当用户按下由 RegisterHotKey 函数注册的热键时，会发布 WM_HOTKEY 消息。该消息被放置在注册该热键的线程所关联的消息队列顶部。
            /// </summary>
            HOTKEY = 0x0312,
            /// <summary>
            /// WM_PRINT 消息发送到窗口，请求它在指定的设备上下文中绘制自身，最常见的是在打印机设备上下文中。
            /// </summary>
            PRINT = 0x0317,
            /// <summary>
            /// WM_PRINTCLIENT 消息发送到窗口，请求它在指定的设备上下文中绘制其客户区，最常见的是在打印机设备上下文中。
            /// </summary>
            PRINTCLIENT = 0x0318,
            /// <summary>
            /// WM_APPCOMMAND 消息通知窗口用户生成了应用程序命令事件，例如使用鼠标单击应用程序命令按钮或在键盘上键入应用程序命令键。
            /// </summary>
            APPCOMMAND = 0x0319,
            /// <summary>
            /// 在主题更改事件之后，WM_THEMECHANGED 消息会广播到每个窗口。主题更改事件的示例包括激活主题、停用主题或从一个主题过渡到另一个主题。
            /// </summary>
            THEMECHANGED = 0x031A,
            /// <summary>
            /// 当剪贴板内容发生更改时发送。
            /// </summary>
            CLIPBOARDUPDATE = 0x031D,
            /// <summary>
            /// 系统会向窗口发送 WM_DWMCOMPOSITIONCHANGED 消息，以指示桌面合成的可用性已发生更改。
            /// </summary>
            DWMCOMPOSITIONCHANGED = 0x031E,
            /// <summary>
            /// 当窗口的非客户区呈现状态发生更改时，会调用 WM_DWMNCRENDERINGCHANGED。只有将标志 DWM_BLURBEHIND.fTransitionOnMaximized 设置为 true 的窗口才会收到此消息。
            /// </summary>
            DWMNCRENDERINGCHANGED = 0x031F,
            /// <summary>
            /// 当着色颜色发生更改时，发送到所有顶层窗口。
            /// </summary>
            DWMCOLORIZATIONCOLORCHANGED = 0x0320,
            /// <summary>
            /// WM_DWMWINDOWMAXIMIZEDCHANGE 会在 DWM 合成的窗口最大化时通知你。你还必须注册此消息。当发送此消息时，你的其他窗口会变为不透明。
            /// </summary>
            DWMWINDOWMAXIMIZEDCHANGE = 0x0321,
            /// <summary>
            /// 发送以请求扩展标题栏信息。窗口通过其 WindowProc 函数接收此消息。
            /// </summary>
            GETTITLEBARINFOEX = 0x033F,
            HANDHELDFIRST = 0x0358,
            HANDHELDLAST = 0x035F,
            AFXFIRST = 0x0360,
            AFXLAST = 0x037F,
            PENWINFIRST = 0x0380,
            PENWINLAST = 0x038F,
            /// <summary>
            /// 应用程序使用 WM_APP 常量来帮助定义私有消息，通常形式为 WM_APP+X，其中 X 是整数值。
            /// </summary>
            APP = 0x8000,
            /// <summary>
            /// 应用程序使用 WM_USER 常量来帮助定义供私有窗口类使用的私有消息，通常形式为 WM_USER+X，其中 X 是整数值。
            /// </summary>
            USER = 0x0400,

            /// <summary>
            /// 应用程序向 Windows 控制面板发送 WM_CPL_LAUNCH 消息，以请求启动控制面板应用程序。
            /// </summary>
            CPL_LAUNCH = USER + 0x1000,
            /// <summary>
            /// 由 WM_CPL_LAUNCH 消息启动的控制面板应用程序关闭时，会发送 WM_CPL_LAUNCHED 消息。WM_CPL_LAUNCHED 消息发送到由启动该应用程序的 WM_CPL_LAUNCH 消息的 wParam 参数所标识的窗口。
            /// </summary>
            CPL_LAUNCHED = USER + 0x1001,
            /// <summary>
            /// WM_SYSTIMER 是一个广为人知但仍未记录文档的消息。Windows 将 WM_SYSTIMER 用于滚动等内部操作。
            /// </summary>
            SYSTIMER = 0x118,

            /// <summary>
            /// 辅助功能状态已更改。
            /// </summary>
            HSHELL_ACCESSIBILITYSTATE = 11,
            /// <summary>
            /// 外壳程序应激活其主窗口。
            /// </summary>
            HSHELL_ACTIVATESHELLWINDOW = 3,
            /// <summary>
            /// 用户完成了输入事件（例如，按下了鼠标上的应用程序命令按钮或键盘上的应用程序命令键），而应用程序未处理该输入生成的 WM_APPCOMMAND 消息。
            /// 如果 Shell 过程处理 WM_COMMAND 消息，则它不应调用 CallNextHookEx。有关更多信息，请参见“返回值”部分。
            /// </summary>
            HSHELL_APPCOMMAND = 12,
            /// <summary>
            /// 窗口正在最小化或最大化。系统需要该窗口最小化矩形的坐标。
            /// </summary>
            HSHELL_GETMINRECT = 5,
            /// <summary>
            /// 键盘语言已更改或加载了新的键盘布局。
            /// </summary>
            HSHELL_LANGUAGE = 8,
            /// <summary>
            /// 任务栏中窗口的标题已重绘。
            /// </summary>
            HSHELL_REDRAW = 6,
            /// <summary>
            /// 用户已选择任务列表。提供任务列表的外壳应用程序应返回 TRUE，以防止 Windows 启动其任务列表。
            /// </summary>
            HSHELL_TASKMAN = 7,
            /// <summary>
            /// 顶层无所有者窗口已创建。系统调用此挂钩时该窗口存在。
            /// </summary>
            HSHELL_WINDOWCREATED = 1,
            /// <summary>
            /// 顶层无所有者窗口即将被销毁。系统调用此挂钩时该窗口仍然存在。
            /// </summary>
            HSHELL_WINDOWDESTROYED = 2,
            /// <summary>
            /// 激活已更改为不同的顶层无所有者窗口。
            /// </summary>
            HSHELL_WINDOWACTIVATED = 4,
            /// <summary>
            /// 顶层窗口正在被替换。系统调用此挂钩时该窗口存在。
            /// </summary>
            HSHELL_WINDOWREPLACED = 13
        }

        #endregion

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, int
                dwMinimumWorkingSetSize, int dwMaximumWorkingSetSize);

        #region Window_Style
        [DllImport("user32.dll")]
        public static extern IntPtr GetMenu(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int GetMenuItemCount(IntPtr hMenu);

        [DllImport("user32.dll")]
        public static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        [DllImport("user32.dll")]
        public static extern bool DrawMenuBar(IntPtr hWnd);

        public static uint MF_BYPOSITION = 0x400;
        public static uint MF_REMOVE = 0x1000;

        // 需要此帮助器静态方法，因为 32 位版本的 user32.dll 不包含此 API
        //（在任何版本的 Windows 上都是如此），因此在运行时链接该方法将失败。该桥接会将请求分派
        // 到正确的函数（32 位模式下为 GetWindowLong，64 位模式下为 GetWindowLongPtr）
        public static IntPtr SetWindowLongPtr(HandleRef hWnd, int nIndex, IntPtr dwNewLong)
        {
            if (IntPtr.Size == 8)
                return SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
            else
                return new IntPtr(SetWindowLong32(hWnd, nIndex, dwNewLong.ToInt32()));

        }

        [DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)]
        public static extern int SetWindowLong32(HandleRef hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", SetLastError = true)]
        public static extern IntPtr SetWindowLongPtr64(HandleRef hWnd, int nIndex, IntPtr dwNewLong);

        #endregion
        //参考：https://docs.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshal.getlastwin32error?view=netframework-4.8
        //[DllImportAttribute("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        //public static extern int MessageBox(IntPtr hwnd, String text, String caption, uint type);

        #region WinDesktopCore

        [Flags]
        public enum SendMessageTimeoutFlags : uint
        {
            SMTO_NORMAL = 0x0,
            SMTO_BLOCK = 0x1,
            SMTO_ABORTIFHUNG = 0x2,
            SMTO_NOTIMEOUTIFNOTHUNG = 0x8,
            SMTO_ERRORONEXIT = 0x20
        }
        public enum AnimateWindowFlags : uint
        {
            AW_HOR_POSITIVE = 0x00000001,
            AW_HOR_NEGATIVE = 0x00000002,
            AW_VER_POSITIVE = 0x00000004,
            AW_VER_NEGATIVE = 0x00000008,
            AW_CENTER = 0x00000010,
            AW_HIDE = 0x00010000,
            AW_ACTIVATE = 0x00020000,
            AW_SLIDE = 0x00040000,
            AW_BLEND = 0x00080000
        }

        [DllImport("user32")]
        public static extern bool AnimateWindow(IntPtr hwnd, int time, AnimateWindowFlags flags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, uint nCmdShow);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpWindowClass, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, SendMessageTimeoutFlags fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, IntPtr windowTitle);

        [DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
        public static extern IntPtr FindWindowByCaption(IntPtr zeroOnly, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetParent(IntPtr child, IntPtr parent);

        #region sendmsg
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(int hWnd, uint Msg, int wParam, int lParam);
        #endregion

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

        /*
        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, long dwNewLong);
        */

        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        public static extern IntPtr GetWindowLongPtr32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        // 需要此静态方法，因为 Win32 不支持
        // 直接调用 GetWindowLongPtr
        public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8)
                return GetWindowLongPtr64(hWnd, nIndex);
            else
                return GetWindowLongPtr32(hWnd, nIndex);
        }

        public enum GWL
        {
            GWL_WNDPROC = (-4),
            GWL_HINSTANCE = (-6),
            GWL_HWNDPARENT = (-8),
            GWL_STYLE = (-16),
            GWL_EXSTYLE = (-20),
            GWL_USERDATA = (-21),
            GWL_ID = (-12)
        }

        public abstract class WindowStyles
        {
            public const uint WS_EX_NOREDIRECTIONBITMAP = 0x00200000;
            public const uint WS_OVERLAPPED = 0x00000000;
            public const uint WS_POPUP = 0x80000000;
            public const uint WS_CHILD = 0x40000000;
            public const uint WS_MINIMIZE = 0x20000000;
            public const uint WS_VISIBLE = 0x10000000;
            public const uint WS_DISABLED = 0x08000000;
            public const uint WS_CLIPSIBLINGS = 0x04000000;
            public const uint WS_CLIPCHILDREN = 0x02000000;
            public const uint WS_MAXIMIZE = 0x01000000;
            public const uint WS_CAPTION = 0x00C00000;     /* WS_BORDER | WS_DLGFRAME  */
            public const uint WS_BORDER = 0x00800000;
            public const uint WS_DLGFRAME = 0x00400000;
            public const uint WS_VSCROLL = 0x00200000;
            public const uint WS_HSCROLL = 0x00100000;
            public const uint WS_SYSMENU = 0x00080000;
            public const uint WS_THICKFRAME = 0x00040000;
            public const uint WS_GROUP = 0x00020000;
            public const uint WS_TABSTOP = 0x00010000;

            public const uint WS_MINIMIZEBOX = 0x00020000;
            public const uint WS_MAXIMIZEBOX = 0x00010000;

            public const uint WS_TILED = WS_OVERLAPPED;
            public const uint WS_ICONIC = WS_MINIMIZE;
            public const uint WS_SIZEBOX = WS_THICKFRAME;
            public const uint WS_TILEDWINDOW = WS_OVERLAPPEDWINDOW;

            // 常见窗口样式

            public const uint WS_OVERLAPPEDWINDOW =
                (WS_OVERLAPPED |
                  WS_CAPTION |
                  WS_SYSMENU |
                  WS_THICKFRAME |
                  WS_MINIMIZEBOX |
                  WS_MAXIMIZEBOX);

            public const uint WS_POPUPWINDOW =
                (WS_POPUP |
                  WS_BORDER |
                  WS_SYSMENU);

            public const uint WS_CHILDWINDOW = WS_CHILD;

            //扩展窗口样式

            public const uint WS_EX_DLGMODALFRAME = 0x00000001;
            public const uint WS_EX_NOPARENTNOTIFY = 0x00000004;
            public const uint WS_EX_TOPMOST = 0x00000008;
            public const uint WS_EX_ACCEPTFILES = 0x00000010;
            public const uint WS_EX_TRANSPARENT = 0x00000020;

            //#if(WINVER >= 0x0400)
            public const uint WS_EX_MDICHILD = 0x00000040;
            public const uint WS_EX_TOOLWINDOW = 0x00000080;
            public const uint WS_EX_WINDOWEDGE = 0x00000100;
            public const uint WS_EX_CLIENTEDGE = 0x00000200;
            public const uint WS_EX_CONTEXTHELP = 0x00000400;

            public const uint WS_EX_RIGHT = 0x00001000;
            public const uint WS_EX_LEFT = 0x00000000;
            public const uint WS_EX_RTLREADING = 0x00002000;
            public const uint WS_EX_LTRREADING = 0x00000000;
            public const uint WS_EX_LEFTSCROLLBAR = 0x00004000;
            public const uint WS_EX_RIGHTSCROLLBAR = 0x00000000;

            public const uint WS_EX_CONTROLPARENT = 0x00010000;
            public const uint WS_EX_STATICEDGE = 0x00020000;
            public const uint WS_EX_APPWINDOW = 0x00040000;

            public const uint WS_EX_OVERLAPPEDWINDOW = (WS_EX_WINDOWEDGE | WS_EX_CLIENTEDGE);
            public const uint WS_EX_PALETTEWINDOW = (WS_EX_WINDOWEDGE | WS_EX_TOOLWINDOW | WS_EX_TOPMOST);
            //#endif /* WINVER >= 0x0400 */

            //#if(_WIN32_WINNT >= 0x0500)
            public const uint WS_EX_LAYERED = 0x00080000;
            //#endif /* _WIN32_WINNT >= 0x0500 */

            //#if(WINVER >= 0x0500)
            public const uint WS_EX_NOINHERITLAYOUT = 0x00100000; // 禁止子级继承镜像
            public const uint WS_EX_LAYOUTRTL = 0x00400000; // 从右到左镜像
                                                            //#endif /* WINVER >= 0x0500 */

            //#if(_WIN32_WINNT >= 0x0500)
            public const uint WS_EX_COMPOSITED = 0x02000000;
            public const uint WS_EX_NOACTIVATE = 0x08000000;
            //#endif /* _WIN32_WINNT >= 0x0500 */
        }


        [DllImport("user32.dll", EntryPoint = "SetWindowPos", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetWindowPos(IntPtr hwnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDesktopWindow();

        [DllImport("Shell32.dll")]
        public static extern int SHChangeNotify(int eventId, int flags, IntPtr item1, IntPtr item2);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.I4)]
        public static extern Int32 SystemParametersInfo(UInt32 uiAction, UInt32 uiParam, String pvParam, UInt32 fWinIni);


        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SystemParametersInfo(
           int uAction, int uParam, [MarshalAs(UnmanagedType.I1)] bool lpvParam,
           int flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SystemParametersInfo(
     int uAction, int uParam, ref int lpvParam,
     int flags);


        public static UInt32 SPIF_SENDWININICHANGE = 0x02;
        public static UInt32 SPI_SETDESKWALLPAPER = 20;
        public static UInt32 SPIF_UPDATEINIFILE = 0x1;
        public static UInt32 SPI_SETCLIENTAREAANIMATION = 0x1043;

        #endregion //WinDesktopCore

        #region keyboard

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetFocus(IntPtr hWnd);

        [DllImport("User32.dll")]
        public static extern int SetForegroundWindow(IntPtr point);

        #endregion keyboard

        #region Pause

        [DllImport("USER32.DLL")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        //..Pause.c
        [Flags]
        public enum ThreadAccess : int
        {
            TERMINATE = (0x0001),
            SUSPEND_RESUME = (0x0002),
            GET_CONTEXT = (0x0008),
            SET_CONTEXT = (0x0010),
            SET_INFORMATION = (0x0020),
            QUERY_INFORMATION = (0x0040),
            SET_THREAD_TOKEN = (0x0080),
            IMPERSONATE = (0x0100),
            DIRECT_IMPERSONATION = (0x0200)
        }

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenThread(ThreadAccess dwDesiredAccess, bool bInheritHandle, uint dwThreadId);
        [DllImport("kernel32.dll")]
        public static extern uint SuspendThread(IntPtr hThread);
        [DllImport("kernel32.dll")]
        public static extern int ResumeThread(IntPtr hThread);

        //..暂停逻辑
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        [DllImport("coredll.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("coredll.dll", SetLastError = true)]
        public static extern int GetModuleFileName(UIntPtr hModule, StringBuilder lpFilename, int nSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowRect(IntPtr hwnd, out RECT rc);

        [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool CloseHandle(IntPtr handle);

        public const int APPCOMMAND_VOLUME_MUTE = 0x80000;
        public const int WM_APPCOMMAND = 0x319;

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessageW(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        #endregion pause

        #region ScreenResolution

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPOS
        {
            public IntPtr hwnd;
            public IntPtr hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public int flags;
        }

        public const int MONITOR_DEFAULTTONULL = 0;
        public const int MONITOR_DEFAULTTOPRIMARY = 1;
        public const int MONITOR_DEFAULTTONEAREST = 2;

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;

            public POINT(int x, int y)
            {
                this.X = x;
                this.Y = y;
            }

            public static implicit operator System.Drawing.Point(POINT p)
            {
                return new System.Drawing.Point(p.X, p.Y);
            }

            public static implicit operator POINT(System.Drawing.Point p)
            {
                return new POINT(p.X, p.Y);
            }
        }

        [DllImport("user32.dll")]
        public static extern bool ScreenToClient(IntPtr hWnd, ref POINT lpPoint);

        [DllImport("user32", ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.I4)]
        public static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, [In, Out] ref RECT rect, [MarshalAs(UnmanagedType.U4)] int cPoints);

        [DllImport("user32", ExactSpelling = true, SetLastError = true)]
        public static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, [In, Out] ref System.Drawing.Point pt, [MarshalAs(UnmanagedType.U4)] int cPoints);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("User32.dll")]
        public static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("User32.dll")]
        public static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);

        //..IsIconic = 已最小化。IsZoomed = 已最大化
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsZoomed(IntPtr hWnd);

        public enum HWNDInsertAfter : int
        {
            HWND_TOP = 0,
            HWND_BOTTOM = 1,
            HWND_TOPMOST = -1,
            HWND_NOTOPMOST = -2
        }

        [Flags]
        public enum SetWindowPosFlags : int
        {
            // ReSharper disable InconsistentNaming

            /// <summary>
            ///     如果调用线程和拥有该窗口的线程附加到不同的输入队列，系统会将请求发布到拥有该窗口的线程。这可防止调用线程在其他线程处理请求时阻塞其执行。
            /// </summary>
            SWP_ASYNCWINDOWPOS = 0x4000,

            /// <summary>
            ///     阻止生成 WM_SYNCPAINT 消息。
            /// </summary>
            SWP_DEFERERASE = 0x2000,

            /// <summary>
            ///     围绕窗口绘制边框（在窗口的类描述中定义）。
            /// </summary>
            SWP_DRAWFRAME = 0x0020,

            /// <summary>
            ///     应用使用 SetWindowLong 函数设置的新边框样式。即使窗口大小未更改，也会向窗口发送 WM_NCCALCSIZE 消息。如果未指定此标志，则仅在更改窗口大小时发送 WM_NCCALCSIZE。
            /// </summary>
            SWP_FRAMECHANGED = 0x0020,

            /// <summary>
            ///     隐藏窗口。
            /// </summary>
            SWP_HIDEWINDOW = 0x0080,

            /// <summary>
            ///     不激活窗口。如果未设置此标志，则窗口会被激活并移动到最顶层或非最顶层组的顶部（取决于 hWndInsertAfter 参数的设置）。
            /// </summary>
            SWP_NOACTIVATE = 0x0010,

            /// <summary>
            ///     丢弃客户区的全部内容。如果未指定此标志，则在调整窗口大小或重新定位后，客户区的有效内容会被保存并复制回客户区。
            /// </summary>
            SWP_NOCOPYBITS = 0x0100,

            /// <summary>
            ///     保留当前位置（忽略 X 和 Y 参数）。
            /// </summary>
            SWP_NOMOVE = 0x0002,

            /// <summary>
            ///     不更改所有者窗口在 Z 顺序中的位置。
            /// </summary>
            SWP_NOOWNERZORDER = 0x0200,

            /// <summary>
            ///     不重绘更改。如果设置此标志，则不会发生任何形式的重新绘制。这适用于客户区、非客户区（包括标题栏和滚动条），以及因窗口移动而露出的父窗口的任何部分。设置此标志后，应用程序必须显式地使窗口和父窗口中需要重绘的任何部分失效或重绘。
            /// </summary>
            SWP_NOREDRAW = 0x0008,

            /// <summary>
            ///     与 SWP_NOOWNERZORDER 标志相同。
            /// </summary>
            SWP_NOREPOSITION = 0x0200,

            /// <summary>
            ///     阻止窗口接收 WM_WINDOWPOSCHANGING 消息。
            /// </summary>
            SWP_NOSENDCHANGING = 0x0400,

            /// <summary>
            ///     保留当前大小（忽略 cx 和 cy 参数）。
            /// </summary>
            SWP_NOSIZE = 0x0001,

            /// <summary>
            ///     保留当前 Z 顺序（忽略 hWndInsertAfter 参数）。
            /// </summary>
            SWP_NOZORDER = 0x0004,

            /// <summary>
            ///     显示窗口。
            /// </summary>
            SWP_SHOWWINDOW = 0x0040,

            // ReSharper restore InconsistentNaming
        }
        #endregion ScreenResolution

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfoEx lpmi);

        // 设备名称字符串的大小
        public const int CCHDEVICENAME = 32;
        /// <summary>
        /// MONITORINFOEX 结构包含有关显示监视器的信息。
        /// GetMonitorInfo 函数将信息存储到 MONITORINFOEX 结构或 MONITORINFO 结构中。
        /// MONITORINFOEX 结构是 MONITORINFO 结构的超集。MONITORINFOEX 结构添加了一个字符串成员，用于包含
        /// 显示监视器的名称。
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MonitorInfoEx
        {
            /// <summary>
            /// 结构的大小（以字节为单位）。在调用 GetMonitorInfo 函数之前，将此成员设置为 sizeof(MONITORINFOEX) (72)。
            /// 这样做可以让该函数确定传递给它的结构类型。
            /// </summary>
            public int Size;

            /// <summary>
            /// 指定显示监视器矩形的 RECT 结构，以虚拟屏幕坐标表示。
            /// 请注意，如果监视器不是主显示监视器，则矩形的某些坐标可能为负值。
            /// </summary>
            public RectStruct Monitor;

            /// <summary>
            /// 指定显示监视器工作区矩形的 RECT 结构，应用程序可以使用该区域，
            /// 以虚拟屏幕坐标表示。Windows 使用此矩形在监视器上最大化应用程序。
            /// rcMonitor 中的其余区域包含系统窗口，例如任务栏和侧边栏。
            /// 请注意，如果监视器不是主显示监视器，则矩形的某些坐标可能为负值。
            /// </summary>
            public RectStruct WorkArea;

            /// <summary>
            /// 显示监视器的属性。
            ///
            /// 此成员可以为以下值：
            ///   1 : MONITORINFOF_PRIMARY
            /// </summary>
            public uint Flags;

            /// <summary>
            /// 指定所使用监视器设备名称的字符串。大多数应用程序不需要显示监视器名称，
            /// 因此可以通过使用 MONITORINFO 结构来节省一些字节。
            /// </summary>
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHDEVICENAME)]
            public string DeviceName;

            public void Init()
            {
                this.Size = 40 + 2 * CCHDEVICENAME;
                this.DeviceName = string.Empty;
            }
        }
        /// <summary>
        /// RECT 结构定义矩形左上角和右下角的坐标。
        /// </summary>
        /// <see cref="http://msdn.microsoft.com/en-us/library/dd162897%28VS.85%29.aspx"/>
        /// <remarks>
        /// 按照惯例，矩形的右边缘和下边缘通常被视为不包含在内。
        /// 换句话说，坐标为 ( right, bottom ) 的像素紧邻矩形外部。
        /// 例如，当 RECT 传递给 FillRect 函数时，矩形填充到但不包括
        /// 像素的右列和底行。此结构与 RECTL 结构相同。
        /// </remarks>
        [StructLayout(LayoutKind.Sequential)]
        public struct RectStruct
        {
            /// <summary>
            /// 矩形左上角的 x 坐标。
            /// </summary>
            public int Left;

            /// <summary>
            /// 矩形左上角的 y 坐标。
            /// </summary>
            public int Top;

            /// <summary>
            /// 矩形右下角的 x 坐标。
            /// </summary>
            public int Right;

            /// <summary>
            /// 矩形右下角的 y 坐标。
            /// </summary>
            public int Bottom;
        }

        #region parent process

        /// <summary>
        /// 用于确定进程父进程的实用工具类。
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct ParentProcessUtilities
        {
            // 这些成员必须与 PROCESS_BASIC_INFORMATION 匹配
            internal IntPtr Reserved1;
            internal IntPtr PebBaseAddress;
            internal IntPtr Reserved2_0;
            internal IntPtr Reserved2_1;
            internal IntPtr UniqueProcessId;
            internal IntPtr InheritedFromUniqueProcessId;

            [DllImport("ntdll.dll")]
            private static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, ref ParentProcessUtilities processInformation, int processInformationLength, out int returnLength);

            /// <summary>
            /// 获取当前进程的父进程。
            /// </summary>
            /// <returns>Process 类的实例。</returns>
            public static Process GetParentProcess()
            {
                return GetParentProcess(Process.GetCurrentProcess().Handle);
            }

            /// <summary>
            /// 获取指定进程的父进程。
            /// </summary>
            /// <param name="id">进程 ID。</param>
            /// <returns>Process 类的实例。</returns>
            public static Process GetParentProcess(int id)
            {
                Process process = Process.GetProcessById(id);
                return GetParentProcess(process.Handle);
            }

            /// <summary>
            /// 获取指定进程的父进程。
            /// </summary>
            /// <param name="handle">进程句柄。</param>
            /// <returns>Process 类的实例。</returns>
            public static Process GetParentProcess(IntPtr handle)
            {
                ParentProcessUtilities pbi = new ParentProcessUtilities();
                int returnLength;
                int status = NtQueryInformationProcess(handle, 0, ref pbi, Marshal.SizeOf(pbi), out returnLength);
                if (status != 0)
                    throw new Win32Exception(status);

                try
                {
                    return Process.GetProcessById(pbi.InheritedFromUniqueProcessId.ToInt32());
                }
                catch (ArgumentException)
                {
                    // 未找到
                    return null;
                }
            }
        }

        #endregion //父进程

        [DllImport("user32.dll")]
        public static extern IntPtr GetTopWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetWindow(IntPtr hWnd, GetWindowType uCmd);

        public enum GetWindowType : uint
        {
            /// <summary>
            /// 检索到的句柄标识 Z 顺序中最高的同类型窗口。
            /// <para/>
            /// 如果指定的窗口是最顶层窗口，则该句柄标识一个最顶层窗口。
            /// 如果指定的窗口是顶层窗口，则该句柄标识一个顶层窗口。
            /// 如果指定的窗口是子窗口，则该句柄标识一个同级窗口。
            /// </summary>
            GW_HWNDFIRST = 0,
            /// <summary>
            /// 检索到的句柄标识 Z 顺序中最低的同类型窗口。
            /// <para />
            /// 如果指定的窗口是最顶层窗口，则该句柄标识一个最顶层窗口。
            /// 如果指定的窗口是顶层窗口，则该句柄标识一个顶层窗口。
            /// 如果指定的窗口是子窗口，则该句柄标识一个同级窗口。
            /// </summary>
            GW_HWNDLAST = 1,
            /// <summary>
            /// 检索到的句柄标识 Z 顺序中位于指定窗口下方的窗口。
            /// <para />
            /// 如果指定的窗口是最顶层窗口，则该句柄标识一个最顶层窗口。
            /// 如果指定的窗口是顶层窗口，则该句柄标识一个顶层窗口。
            /// 如果指定的窗口是子窗口，则该句柄标识一个同级窗口。
            /// </summary>
            GW_HWNDNEXT = 2,
            /// <summary>
            /// 检索到的句柄标识 Z 顺序中位于指定窗口上方的窗口。
            /// <para />
            /// 如果指定的窗口是最顶层窗口，则该句柄标识一个最顶层窗口。
            /// 如果指定的窗口是顶层窗口，则该句柄标识一个顶层窗口。
            /// 如果指定的窗口是子窗口，则该句柄标识一个同级窗口。
            /// </summary>
            GW_HWNDPREV = 3,
            /// <summary>
            /// 检索到的句柄标识指定窗口的所有者窗口（如果有）。
            /// </summary>
            GW_OWNER = 4,
            /// <summary>
            /// 检索到的句柄标识 Z 顺序顶部的子窗口，
            /// 前提是指定的窗口是父窗口；否则，检索到的句柄为 NULL。
            /// 该函数仅检查指定窗口的子窗口。它不检查后代窗口。
            /// </summary>
            GW_CHILD = 5,
            /// <summary>
            /// 检索到的句柄标识由指定窗口拥有的已启用弹出窗口（
            /// 搜索使用通过 GW_HWNDNEXT 找到的第一个此类窗口）；否则，如果没有已启用的
            /// 弹出窗口，检索到的句柄是指定窗口的句柄。
            /// </summary>
            GW_ENABLEDPOPUP = 6
        }

        #region shell

        [DllImport("shell32.dll")]
        public static extern void SHGetSetSettings(ref SHELLSTATE lpss, SSF dwMask, bool bSet);

        [StructLayout(LayoutKind.Sequential)]
        public struct SHELLSTATE
        {
            public uint flags_1;
            public uint dwWin95Unused;
            public uint uWin95Unused;
            public int lParamSort;
            public int iSortDirection;
            public uint version;
            public uint uNotUsed;
            public uint flags_2;

            public bool fShowAllObjects
            {
                get { return (flags_1 & 0x00000001u) == 0x00000001u; }
                set { if (value) { flags_1 |= 0x00000001u; } else { flags_1 &= ~0x00000001u; } }
            }
            public bool fShowExtensions
            {
                get { return (flags_1 & 0x00000002u) == 0x00000002u; }
                set { if (value) { flags_1 |= 0x00000002u; } else { flags_1 &= ~0x00000002u; } }
            }
            public bool fNoConfirmRecycle
            {
                get { return (flags_1 & 0x00000004u) == 0x00000004u; }
                set { if (value) { flags_1 |= 0x00000004u; } else { flags_1 &= ~0x00000004u; } }
            }
            public bool fShowSysFiles
            {
                get { return (flags_1 & 0x00000008u) == 0x00000008u; }
                set { if (value) { flags_1 |= 0x00000008u; } else { flags_1 &= ~0x00000008u; } }
            }
            public bool fShowCompColor
            {
                get { return (flags_1 & 0x00000010u) == 0x00000010u; }
                set { if (value) { flags_1 |= 0x00000010u; } else { flags_1 &= ~0x00000010u; } }
            }
            public bool fDoubleClickInWebView
            {
                get { return (flags_1 & 0x00000020u) == 0x00000020u; }
                set { if (value) { flags_1 |= 0x00000020u; } else { flags_1 &= ~0x00000020u; } }
            }
            public bool fDesktopHTML
            {
                get { return (flags_1 & 0x00000040u) == 0x00000040u; }
                set { if (value) { flags_1 |= 0x00000040u; } else { flags_1 &= ~0x00000040u; } }
            }
            public bool fWin95Classic
            {
                get { return (flags_1 & 0x00000080u) == 0x00000080u; }
                set { if (value) { flags_1 |= 0x00000080u; } else { flags_1 &= ~0x00000080u; } }
            }
            public bool fDontPrettyPath
            {
                get { return (flags_1 & 0x00000100u) == 0x00000100u; }
                set { if (value) { flags_1 |= 0x00000100u; } else { flags_1 &= ~0x00000100u; } }
            }
            public bool fShowAttribCol
            {
                get { return (flags_1 & 0x00000200u) == 0x00000200u; }
                set { if (value) { flags_1 |= 0x00000200u; } else { flags_1 &= ~0x00000200u; } }
            }
            public bool fMapNetDrvBtn
            {
                get { return (flags_1 & 0x00000400u) == 0x00000400u; }
                set { if (value) { flags_1 |= 0x00000400u; } else { flags_1 &= ~0x00000400u; } }
            }
            public bool fShowInfoTip
            {
                get { return (flags_1 & 0x00000800u) == 0x00000800u; }
                set { if (value) { flags_1 |= 0x00000800u; } else { flags_1 &= ~0x00000800u; } }
            }
            public bool fHideIcons
            {
                get { return (flags_1 & 0x00001000u) == 0x00001000u; }
                set { if (value) { flags_1 |= 0x00001000u; } else { flags_1 &= ~0x00001000u; } }
            }
            public bool fWebView
            {
                get { return (flags_1 & 0x00002000u) == 0x00002000u; }
                set { if (value) { flags_1 |= 0x00002000u; } else { flags_1 &= ~0x00002000u; } }
            }
            public bool fFilter
            {
                get { return (flags_1 & 0x00004000u) == 0x00004000u; }
                set { if (value) { flags_1 |= 0x00004000u; } else { flags_1 &= ~0x00004000u; } }
            }
            public bool fShowSuperHidden
            {
                get { return (flags_1 & 0x00008000u) == 0x00008000u; }
                set { if (value) { flags_1 |= 0x00008000u; } else { flags_1 &= ~0x00008000u; } }
            }
            public bool fNoNetCrawling
            {
                get { return (flags_1 & 0x00010000u) == 0x00010000u; }
                set { if (value) { flags_1 |= 0x00010000u; } else { flags_1 &= ~0x00010000u; } }
            }

            public bool fSepProcess
            {
                get { return (flags_2 & 0x00000001u) == 0x00000001u; }
                set { if (value) { flags_2 |= 0x00000001u; } else { flags_2 &= ~0x00000001u; } }
            }
            public bool fStartPanelOn
            {
                get { return (flags_2 & 0x00000002u) == 0x00000002u; }
                set { if (value) { flags_2 |= 0x00000002u; } else { flags_2 &= ~0x00000002u; } }
            }
            public bool fShowStartPage
            {
                get { return (flags_2 & 0x00000004u) == 0x00000004u; }
                set { if (value) { flags_2 |= 0x00000004u; } else { flags_2 &= ~0x00000004u; } }
            }
            public bool fAutoCheckSelect
            {
                get { return (flags_2 & 0x00000008u) == 0x00000008u; }
                set { if (value) { flags_2 |= 0x00000008u; } else { flags_2 &= ~0x00000008u; } }
            }
            public bool fIconsOnly
            {
                get { return (flags_2 & 0x00000010u) == 0x00000010u; }
                set { if (value) { flags_2 |= 0x00000010u; } else { flags_2 &= ~0x00000010u; } }
            }
            public bool fShowTypeOverlay
            {
                get { return (flags_2 & 0x00000020u) == 0x00000020u; }
                set { if (value) { flags_2 |= 0x00000020u; } else { flags_2 &= ~0x00000020u; } }
            }
            public bool fShowStatusBar
            {
                get { return (flags_2 & 0x00000040u) == 0x00000040u; }
                set { if (value) { flags_2 |= 0x00000040u; } else { flags_2 &= ~0x00000040u; } }
            }
        }
        [Flags]
        public enum SSF : uint
        {
            SSF_SHOWALLOBJECTS = 0x00000001,
            SSF_SHOWEXTENSIONS = 0x00000002,
            SSF_HIDDENFILEEXTS = 0x00000004,
            SSF_SERVERADMINUI = 0x00000004,
            SSF_SHOWCOMPCOLOR = 0x00000008,
            SSF_SORTCOLUMNS = 0x00000010,
            SSF_SHOWSYSFILES = 0x00000020,
            SSF_DOUBLECLICKINWEBVIEW = 0x00000080,
            SSF_SHOWATTRIBCOL = 0x00000100,
            SSF_DESKTOPHTML = 0x00000200,
            SSF_WIN95CLASSIC = 0x00000400,
            SSF_DONTPRETTYPATH = 0x00000800,
            SSF_MAPNETDRVBUTTON = 0x00001000,
            SSF_SHOWINFOTIP = 0x00002000,
            SSF_HIDEICONS = 0x00004000,
            SSF_NOCONFIRMRECYCLE = 0x00008000,
            SSF_FILTER = 0x00010000,
            SSF_WEBVIEW = 0x00020000,
            SSF_SHOWSUPERHIDDEN = 0x00040000,
            SSF_SEPPROCESS = 0x00080000,
            SSF_NONETCRAWLING = 0x00100000,
            SSF_STARTPANELON = 0x00200000,
            SSF_SHOWSTARTPAGE = 0x00400000,
            SSF_AUTOCHECKSELECT = 0x00800000,
            SSF_ICONSONLY = 0x01000000,
            SSF_SHOWTYPEOVERLAY = 0x02000000,
            SSF_SHOWSTATUSBAR = 0x04000000
        }

        #endregion //外壳程序

        #region display mgr

        #region SPI
        /// <summary>
        /// SPI_ 系统范围的参数 - 用于 SystemParametersInfo 函数
        /// </summary>
        [Description("SPI_(System-wide parameter - Used in SystemParametersInfo function )")]
        public enum SPI : uint
        {
            /// <summary>
            /// 确定警告蜂鸣器是否打开。
            /// pvParam 参数必须指向一个 BOOL 变量，若蜂鸣器打开则接收 TRUE，若关闭则接收 FALSE。
            /// </summary>
            SPI_GETBEEP = 0x0001,

            /// <summary>
            /// 打开或关闭警告蜂鸣器。uiParam 参数指定 TRUE 表示打开，FALSE 表示关闭。
            /// </summary>
            SPI_SETBEEP = 0x0002,

            /// <summary>
            /// 检索两个鼠标阈值和鼠标速度。
            /// </summary>
            SPI_GETMOUSE = 0x0003,

            /// <summary>
            /// 设置两个鼠标阈值和鼠标速度。
            /// </summary>
            SPI_SETMOUSE = 0x0004,

            /// <summary>
            /// 检索边框倍数因子，该因子确定窗口调整大小边框的宽度。
            /// pvParam 参数必须指向一个接收此值的整数变量。
            /// </summary>
            SPI_GETBORDER = 0x0005,

            /// <summary>
            /// 设置边框倍数因子，该因子确定窗口调整大小边框的宽度。
            /// uiParam 参数指定新值。
            /// </summary>
            SPI_SETBORDER = 0x0006,

            /// <summary>
            /// 检索键盘重复速度设置，其值范围为 0（约每秒重复 2.5 次）
            /// 到 31（约每秒重复 30 次）。实际重复速率取决于硬件，可能与
            /// 线性比例相差多达 20%。pvParam 参数必须指向一个接收该设置的 DWORD 变量
            /// </summary>
            SPI_GETKEYBOARDSPEED = 0x000A,

            /// <summary>
            /// 设置键盘重复速度设置。uiParam 参数必须指定 0
            /// （约每秒重复 2.5 次）到 31（约每秒重复 30 次）范围内的值。
            /// 实际重复速率取决于硬件，可能与线性比例相差多达 20%。
            /// 如果 uiParam 大于 31，则将该参数设置为 31。
            /// </summary>
            SPI_SETKEYBOARDSPEED = 0x000B,

            /// <summary>
            /// 未实现。
            /// </summary>
            SPI_LANGDRIVER = 0x000C,

            /// <summary>
            /// 设置或检索图标单元的宽度（以像素为单位）。系统使用此矩形在大图标视图中排列图标。
            /// 要设置此值，请将 uiParam 设置为新值，并将 pvParam 设置为 null。不能将此值设置为小于 SM_CXICON。
            /// 要检索此值，pvParam 必须指向一个接收当前值的整数。
            /// </summary>
            SPI_ICONHORIZONTALSPACING = 0x000D,

            /// <summary>
            /// 检索屏幕保护程序超时值（以秒为单位）。pvParam 参数必须指向一个接收该值的整数变量。
            /// </summary>
            SPI_GETSCREENSAVETIMEOUT = 0x000E,

            /// <summary>
            /// 将屏幕保护程序超时值设置为 uiParam 参数的值。该值是系统在激活屏幕保护程序之前
            /// 必须保持空闲的时间（以秒为单位）。
            /// </summary>
            SPI_SETSCREENSAVETIMEOUT = 0x000F,

            /// <summary>
            /// 确定屏幕保护是否已启用。pvParam 参数必须指向一个 bool 变量，若屏幕保护已启用则接收 TRUE，
            /// 否则接收 FALSE。
            /// 不适用于 Windows 7：http://msdn.microsoft.com/en-us/library/windows/desktop/ms724947(v=vs.85).aspx
            /// </summary>
            SPI_GETSCREENSAVEACTIVE = 0x0010,

            /// <summary>
            /// 设置屏幕保护程序的状态。uiParam 参数指定 TRUE 以激活屏幕保护，或指定 FALSE 以停用。
            /// </summary>
            SPI_SETSCREENSAVEACTIVE = 0x0011,

            /// <summary>
            /// 检索桌面大小调整网格的当前粒度值。pvParam 参数必须指向一个接收粒度的
            /// 整数变量。
            /// </summary>
            SPI_GETGRIDGRANULARITY = 0x0012,

            /// <summary>
            /// 将桌面大小调整网格的粒度设置为 uiParam 参数的值。
            /// </summary>
            SPI_SETGRIDGRANULARITY = 0x0013,

            /// <summary>
            /// 设置桌面墙纸。pvParam 参数的值决定新的墙纸。要指定墙纸位图，
            /// 请将 pvParam 设置为指向包含位图文件名称的以 null 结尾的字符串。将 pvParam 设置为 "" 会移除墙纸。
            /// 将 pvParam 设置为 SETWALLPAPER_DEFAULT 或 null 会恢复为默认墙纸。
            /// </summary>
            SPI_SETDESKWALLPAPER = 0x0014,

            /// <summary>
            /// 通过使 Windows 从 WIN.INI 文件读取 Pattern= 设置来设置当前桌面图案。
            /// </summary>
            SPI_SETDESKPATTERN = 0x0015,

            /// <summary>
            /// 检索键盘重复延迟设置，其值范围为 0（约 250 毫秒延迟）到 3
            /// （约 1 秒延迟）。与每个值关联的实际延迟可能因硬件而异。pvParam 参数必须指向一个接收该设置的整数变量。
            /// </summary>
            SPI_GETKEYBOARDDELAY = 0x0016,

            /// <summary>
            /// 设置键盘重复延迟设置。uiParam 参数必须指定 0、1、2 或 3，其中 0 设置最短延迟
            /// （约 250 毫秒），3 设置最长延迟（约 1 秒）。与每个值关联的实际延迟可能
            /// 因硬件而异。
            /// </summary>
            SPI_SETKEYBOARDDELAY = 0x0017,

            /// <summary>
            /// 设置或检索图标单元的高度（以像素为单位）。
            /// 要设置此值，请将 uiParam 设置为新值，并将 pvParam 设置为 null。不能将此值设置为小于 SM_CYICON。
            /// 要检索此值，pvParam 必须指向一个接收当前值的整数。
            /// </summary>
            SPI_ICONVERTICALSPACING = 0x0018,

            /// <summary>
            /// 确定是否启用图标标题换行。pvParam 参数必须指向一个 bool 变量，若启用则接收 TRUE，
            /// 如果启用，否则为 FALSE。
            /// </summary>
            SPI_GETICONTITLEWRAP = 0x0019,

            /// <summary>
            /// 打开或关闭图标标题换行。uiParam 参数指定 TRUE 表示打开，FALSE 表示关闭。
            /// </summary>
            SPI_SETICONTITLEWRAP = 0x001A,

            /// <summary>
            /// 确定弹出菜单相对于对应菜单栏项是左对齐还是右对齐。
            /// pvParam 参数必须指向一个 bool 变量，若左对齐则接收 TRUE，否则接收 FALSE。
            /// </summary>
            SPI_GETMENUDROPALIGNMENT = 0x001B,

            /// <summary>
            /// 设置弹出菜单的对齐值。uiParam 参数指定 TRUE 表示右对齐，FALSE 表示左对齐。
            /// </summary>
            SPI_SETMENUDROPALIGNMENT = 0x001C,

            /// <summary>
            /// 将双击矩形的宽度设置为 uiParam 参数的值。
            /// 双击矩形是指双击的第二次单击必须落在其中才能被注册
            /// 为双击的矩形。
            /// 要检索双击矩形的宽度，请使用 SM_CXDOUBLECLK 标志调用 GetSystemMetrics。
            /// </summary>
            SPI_SETDOUBLECLKWIDTH = 0x001D,

            /// <summary>
            /// 将双击矩形的高度设置为 uiParam 参数的值。
            /// 双击矩形是指双击的第二次单击必须落在其中才能被注册
            /// 为双击的矩形。
            /// 要检索双击矩形的高度，请使用 SM_CYDOUBLECLK 标志调用 GetSystemMetrics。
            /// </summary>
            SPI_SETDOUBLECLKHEIGHT = 0x001E,

            /// <summary>
            /// 检索当前图标标题字体的逻辑字体信息。uiParam 参数指定 LOGFONT 结构的大小，
            /// pvParam 参数必须指向要填充的 LOGFONT 结构。
            /// </summary>
            SPI_GETICONTITLELOGFONT = 0x001F,

            /// <summary>
            /// 将鼠标的双击时间设置为 uiParam 参数的值。双击时间是双击的第一次和第二次单击之间
            /// 可能出现的最大毫秒数。你也可以调用 SetDoubleClickTime
            /// 函数来设置双击时间。要获取当前双击时间，请调用 GetDoubleClickTime 函数。
            /// </summary>
            SPI_SETDOUBLECLICKTIME = 0x0020,

            /// <summary>
            /// 交换或恢复鼠标左键和右键的含义。uiParam 参数指定 TRUE 以交换按钮含义，
            /// 或指定 FALSE 以恢复其原始含义。
            /// </summary>
            SPI_SETMOUSEBUTTONSWAP = 0x0021,

            /// <summary>
            /// 设置用于图标标题的字体。uiParam 参数指定 LOGFONT 结构的大小，
            /// pvParam 参数必须指向 LOGFONT 结构。
            /// </summary>
            SPI_SETICONTITLELOGFONT = 0x0022,

            /// <summary>
            /// 此标志已过时。早期版本的系统使用此标志来确定是否启用了 ALT+TAB 快速任务切换。
            /// 对于 Windows 95、Windows 98 和 Windows NT 4.0 及更高版本，快速任务切换始终启用。
            /// </summary>
            SPI_GETFASTTASKSWITCH = 0x0023,

            /// <summary>
            /// 此标志已过时。早期版本的系统使用此标志启用或禁用 ALT+TAB 快速任务切换。
            /// 对于 Windows 95、Windows 98 和 Windows NT 4.0 及更高版本，快速任务切换始终启用。
            /// </summary>
            SPI_SETFASTTASKSWITCH = 0x0024,

            //#if(WINVER >= 0x0400)
            /// <summary>
            /// 打开或关闭完整窗口的拖动。uiParam 参数指定 TRUE 表示打开，FALSE 表示关闭。
            /// Windows 95：仅当安装了 Windows Plus! 时才支持此标志。请参见 SPI_GETWINDOWSEXTENSION。
            /// </summary>
            SPI_SETDRAGFULLWINDOWS = 0x0025,

            /// <summary>
            /// 确定是否启用完整窗口的拖动。pvParam 参数必须指向一个 BOOL 变量，若启用则接收 TRUE
            /// 如果启用，否则为 FALSE。
            /// Windows 95：仅当安装了 Windows Plus! 时才支持此标志。请参见 SPI_GETWINDOWSEXTENSION。
            /// </summary>
            SPI_GETDRAGFULLWINDOWS = 0x0026,

            /// <summary>
            /// 检索与非最小化窗口的非客户区关联的度量。pvParam 参数必须指向
            /// 一个接收信息的 NONCLIENTMETRICS 结构。将此结构的 cbSize 成员和 uiParam 参数
            /// 设置为 sizeof(NONCLIENTMETRICS)。
            /// </summary>
            SPI_GETNONCLIENTMETRICS = 0x0029,

            /// <summary>
            /// 设置与非最小化窗口的非客户区关联的度量。pvParam 参数必须指向
            /// 一个包含新参数的 NONCLIENTMETRICS 结构。将此结构的 cbSize 成员
            /// 和 uiParam 参数设置为 sizeof(NONCLIENTMETRICS)。此外，LOGFONT 结构的 lfHeight 成员必须为负值。
            /// </summary>
            SPI_SETNONCLIENTMETRICS = 0x002A,

            /// <summary>
            /// 检索与最小化窗口关联的度量。pvParam 参数必须指向一个接收信息的 MINIMIZEDMETRICS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(MINIMIZEDMETRICS)。
            /// </summary>
            SPI_GETMINIMIZEDMETRICS = 0x002B,

            /// <summary>
            /// 设置与最小化窗口关联的度量。pvParam 参数必须指向
            /// 一个包含新参数的 MINIMIZEDMETRICS 结构。将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(MINIMIZEDMETRICS)。
            /// </summary>
            SPI_SETMINIMIZEDMETRICS = 0x002C,

            /// <summary>
            /// 检索与图标关联的度量。pvParam 参数必须指向一个接收信息的 ICONMETRICS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(ICONMETRICS)。
            /// </summary>
            SPI_GETICONMETRICS = 0x002D,

            /// <summary>
            /// 设置与图标关联的度量。pvParam 参数必须指向一个包含
            /// 新参数的 ICONMETRICS 结构。将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(ICONMETRICS)。
            /// </summary>
            SPI_SETICONMETRICS = 0x002E,

            /// <summary>
            /// 设置工作区的大小。工作区是屏幕上未被系统任务栏
            /// 或应用程序桌面工具栏遮挡的部分。pvParam 参数是指向 RECT 结构的指针，该结构指定新的工作区矩形，
            /// 以虚拟屏幕坐标表示。在具有多个显示监视器的系统中，该函数设置包含指定矩形的
            /// 监视器的工作区。
            /// </summary>
            SPI_SETWORKAREA = 0x002F,

            /// <summary>
            /// 检索主显示监视器上工作区的大小。工作区是屏幕上未被
            /// 系统任务栏或应用程序桌面工具栏遮挡的部分。pvParam 参数必须指向一个接收
            /// 工作区坐标（以虚拟屏幕坐标表示）的 RECT 结构。
            /// 要获取非主显示监视器的工作区，请调用 GetMonitorInfo 函数。
            /// </summary>
            SPI_GETWORKAREA = 0x0030,

            /// <summary>
            /// Windows Me/98/95：笔窗口正在加载或卸载。加载时 uiParam 参数为 TRUE，
            /// 卸载笔窗口时为 FALSE。pvParam 参数为 null。
            /// </summary>
            SPI_SETPENWINDOWS = 0x0031,

            /// <summary>
            /// 检索有关“高对比度”辅助功能的信息。pvParam 参数必须指向一个接收信息的 HIGHCONTRAST 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(HIGHCONTRAST)。
            /// 有关一般讨论，请参见备注。
            /// Windows NT：不支持此值。
            /// </summary>
            /// <remarks>
            /// 高对比度配色方案与高对比度模式之间存在区别。高对比度配色方案会
            /// 将系统颜色更改为具有明显对比度的颜色；你可以通过控制面板中的“显示选项”切换到此配色方案。
            /// 高对比度模式使用 SPI_GETHIGHCONTRAST 和 SPI_SETHIGHCONTRAST，建议应用程序针对视障用户
            /// 修改其外观。它涉及向用户发出声音警告以及自定义配色方案
            /// （使用控制面板中的“辅助功能选项”）。有关更多信息，请参见 MSDN 上的 HIGHCONTRAST。
            /// 有关一般辅助功能特性的更多信息，请参见 MSDN 上的 Accessibility。
            /// </remarks>
            SPI_GETHIGHCONTRAST = 0x0042,

            /// <summary>
            /// 设置“高对比度”辅助功能的参数。pvParam 参数必须指向一个包含新参数的 HIGHCONTRAST 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(HIGHCONTRAST)。
            /// Windows NT：不支持此值。
            /// </summary>
            SPI_SETHIGHCONTRAST = 0x0043,

            /// <summary>
            /// 确定用户是否依赖键盘而不是鼠标，并希望应用程序显示键盘界面，
            /// 这些界面原本会被隐藏。pvParam 参数必须指向一个 BOOL 变量，若用户依赖键盘则接收 TRUE；
            /// 否则接收 FALSE。
            /// Windows NT：不支持此值。
            /// </summary>
            SPI_GETKEYBOARDPREF = 0x0044,

            /// <summary>
            /// 设置键盘偏好。uiParam 参数指定 TRUE 表示用户依赖键盘而不是鼠标，
            /// 并希望应用程序显示原本会隐藏的键盘界面；否则 uiParam 为 FALSE。
            /// Windows NT：不支持此值。
            /// </summary>
            SPI_SETKEYBOARDPREF = 0x0045,

            /// <summary>
            /// 确定屏幕审阅实用程序是否正在运行。屏幕审阅实用程序将文本信息定向到输出设备，
            /// 例如语音合成器或盲文显示器。设置此标志后，在原本以图形方式呈现信息的情况下，
            /// 应用程序应提供文本信息。
            /// pvParam 参数是指向 BOOL 变量的指针，若屏幕审阅实用程序正在运行则接收 TRUE，否则接收 FALSE。
            /// Windows NT：不支持此值。
            /// </summary>
            SPI_GETSCREENREADER = 0x0046,

            /// <summary>
            /// 确定屏幕审阅实用程序是否正在运行。uiParam 参数指定 TRUE 表示打开，FALSE 表示关闭。
            /// Windows NT：不支持此值。
            /// </summary>
            SPI_SETSCREENREADER = 0x0047,

            /// <summary>
            /// 检索与用户操作关联的动画效果。pvParam 参数必须指向一个接收信息的 ANIMATIONINFO 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(ANIMATIONINFO)。
            /// </summary>
            SPI_GETANIMATION = 0x0048,

            /// <summary>
            /// 设置与用户操作关联的动画效果。pvParam 参数必须指向一个包含新参数的 ANIMATIONINFO 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(ANIMATIONINFO)。
            /// </summary>
            SPI_SETANIMATION = 0x0049,

            /// <summary>
            /// 确定是否启用字体平滑功能。此功能使用字体抗锯齿，通过以不同灰度级别
            /// 通过以不同灰度级别绘制像素。
            /// pvParam 参数必须指向一个 BOOL 变量，若该功能已启用则接收 TRUE，否则接收 FALSE。
            /// Windows 95：仅当安装了 Windows Plus! 时才支持此标志。请参见 SPI_GETWINDOWSEXTENSION。
            /// </summary>
            SPI_GETFONTSMOOTHING = 0x004A,

            /// <summary>
            /// 启用或禁用字体平滑功能，该功能使用字体抗锯齿使字体曲线看起来更平滑
            /// 通过以不同灰度级别绘制像素。
            /// 要启用该功能，请将 uiParam 参数设置为 TRUE。要禁用该功能，请将 uiParam 设置为 FALSE。
            /// Windows 95：仅当安装了 Windows Plus! 时才支持此标志。请参见 SPI_GETWINDOWSEXTENSION。
            /// </summary>
            SPI_SETFONTSMOOTHING = 0x004B,

            /// <summary>
            /// 设置用于检测拖动操作开始的矩形宽度（以像素为单位）。将 uiParam 设置为新值。
            /// 要检索拖动宽度，请使用 SM_CXDRAG 标志调用 GetSystemMetrics。
            /// </summary>
            SPI_SETDRAGWIDTH = 0x004C,

            /// <summary>
            /// 设置用于检测拖动操作开始的矩形高度（以像素为单位）。将 uiParam 设置为新值。
            /// 要检索拖动高度，请使用 SM_CYDRAG 标志调用 GetSystemMetrics。
            /// </summary>
            SPI_SETDRAGHEIGHT = 0x004D,

            /// <summary>
            /// 内部使用；应用程序不应使用此值。
            /// </summary>
            SPI_SETHANDHELD = 0x004E,

            /// <summary>
            /// 检索屏幕保护低功耗阶段的超时值。pvParam 参数必须指向一个
            /// 接收该值的整数变量。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_GETLOWPOWERTIMEOUT = 0x004F,

            /// <summary>
            /// 检索屏幕保护关闭阶段的超时值。pvParam 参数必须指向一个整数变量
            /// 接收该值的整数变量。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_GETPOWEROFFTIMEOUT = 0x0050,

            /// <summary>
            /// 设置屏幕保护低功耗阶段的超时值（以秒为单位）。uiParam 参数指定新值。
            /// pvParam 参数必须为 null。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_SETLOWPOWERTIMEOUT = 0x0051,

            /// <summary>
            /// 设置屏幕保护关闭阶段的超时值（以秒为单位）。uiParam 参数指定新值。
            /// pvParam 参数必须为 null。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_SETPOWEROFFTIMEOUT = 0x0052,

            /// <summary>
            /// 确定屏幕保护的低功耗阶段是否已启用。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_GETLOWPOWERACTIVE = 0x0053,

            /// <summary>
            /// 确定屏幕保护的关闭阶段是否已启用。pvParam 参数必须指向一个 BOOL 变量
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_GETPOWEROFFACTIVE = 0x0054,

            /// <summary>
            /// 激活或停用屏幕保护的低功耗阶段。将 uiParam 设置为 1 以激活，或设置为零以停用。
            /// pvParam 参数必须为 null。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_SETLOWPOWERACTIVE = 0x0055,

            /// <summary>
            /// 激活或停用屏幕保护的关闭阶段。将 uiParam 设置为 1 以激活，或设置为零以停用。
            /// pvParam 参数必须为 null。此标志仅支持 32 位应用程序。
            /// Windows NT、Windows Me/98：此标志支持 16 位和 32 位应用程序。
            /// Windows 95：此标志仅支持 16 位应用程序。
            /// </summary>
            SPI_SETPOWEROFFACTIVE = 0x0056,

            /// <summary>
            /// 重新加载系统光标。将 uiParam 参数设置为零，将 pvParam 参数设置为 null。
            /// </summary>
            SPI_SETCURSORS = 0x0057,

            /// <summary>
            /// 重新加载系统图标。将 uiParam 参数设置为零，将 pvParam 参数设置为 null。
            /// </summary>
            SPI_SETICONS = 0x0058,

            /// <summary>
            /// 检索系统默认输入语言的输入区域设置标识符。pvParam 参数必须指向
            /// 一个接收此值的 HKL 变量。有关更多信息，请参见 MSDN 上的“语言、区域设置和键盘布局”。
            /// </summary>
            SPI_GETDEFAULTINPUTLANG = 0x0059,

            /// <summary>
            /// 设置系统外壳和应用程序的默认输入语言。指定的语言必须可以使用当前系统字符集
            /// 显示。pvParam 参数必须指向一个包含默认语言输入区域设置标识符的
            /// HKL 变量。有关更多信息，请参见 MSDN 上的“语言、区域设置和键盘布局”。
            /// </summary>
            SPI_SETDEFAULTINPUTLANG = 0x005A,

            /// <summary>
            /// 设置用于在输入语言之间切换的热键集。不使用 uiParam 和 pvParam 参数。
            /// 该值通过再次读取注册表来设置键盘属性表中的快捷键。使用此标志之前必须设置注册表。注册表中的路径为 \HKEY_CURRENT_USER\keyboard layout\toggle。有效值为 "1" = ALT+SHIFT，"2" = CTRL+SHIFT，"3" = 无。
            /// </summary>
            SPI_SETLANGTOGGLE = 0x005B,

            /// <summary>
            /// Windows 95：确定是否安装了 Windows 扩展 Windows Plus!。将 uiParam 参数设置为 1。
            /// 不使用 pvParam 参数。如果安装了该扩展，函数返回 TRUE，否则返回 FALSE。
            /// </summary>
            SPI_GETWINDOWSEXTENSION = 0x005C,

            /// <summary>
            /// 启用或禁用鼠标轨迹功能，该功能通过短暂显示
            /// 一串光标并快速擦除它们来提高鼠标光标移动的可见性。
            /// 要禁用该功能，请将 uiParam 参数设置为零或 1。要启用该功能，请将 uiParam 设置为大于 1 的值，
            /// 以指示轨迹中绘制的光标数量。
            /// Windows 2000/NT：不支持此值。
            /// </summary>
            SPI_SETMOUSETRAILS = 0x005D,

            /// <summary>
            /// 确定是否启用鼠标轨迹功能。此功能通过短暂显示一串光标并快速擦除它们，
            /// 提高鼠标光标移动的可见性。
            /// pvParam 参数必须指向一个接收值的整数变量。如果值为零或 1，则禁用该功能。
            /// 如果值大于 1，则启用该功能，并且该值指示轨迹中绘制的光标数量。
            /// 不使用 uiParam 参数。
            /// Windows 2000/NT：不支持此值。
            /// </summary>
            SPI_GETMOUSETRAILS = 0x005E,

            /// <summary>
            /// Windows Me/98：内部使用；应用程序不应使用此标志。
            /// </summary>
            SPI_SETSCREENSAVERRUNNING = 0x0061,

            /// <summary>
            /// 与 SPI_SETSCREENSAVERRUNNING 相同。
            /// </summary>
            SPI_SCREENSAVERRUNNING = SPI_SETSCREENSAVERRUNNING,
            //#endif /* WINVER >= 0x0400 */

            /// <summary>
            /// 检索有关 FilterKeys 辅助功能的信息。pvParam 参数必须指向一个接收信息的 FILTERKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(FILTERKEYS)。
            /// </summary>
            SPI_GETFILTERKEYS = 0x0032,

            /// <summary>
            /// 设置 FilterKeys 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 FILTERKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(FILTERKEYS)。
            /// </summary>
            SPI_SETFILTERKEYS = 0x0033,

            /// <summary>
            /// 检索有关 ToggleKeys 辅助功能的信息。pvParam 参数必须指向一个接收信息的 TOGGLEKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(TOGGLEKEYS)。
            /// </summary>
            SPI_GETTOGGLEKEYS = 0x0034,

            /// <summary>
            /// 设置 ToggleKeys 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 TOGGLEKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(TOGGLEKEYS)。
            /// </summary>
            SPI_SETTOGGLEKEYS = 0x0035,

            /// <summary>
            /// 检索有关 MouseKeys 辅助功能的信息。pvParam 参数必须指向一个接收信息的 MOUSEKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(MOUSEKEYS)。
            /// </summary>
            SPI_GETMOUSEKEYS = 0x0036,

            /// <summary>
            /// 设置 MouseKeys 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 MOUSEKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(MOUSEKEYS)。
            /// </summary>
            SPI_SETMOUSEKEYS = 0x0037,

            /// <summary>
            /// 确定“显示声音”辅助功能标志是打开还是关闭。如果已打开，用户要求应用程序
            /// 在原本仅以声音形式呈现信息的情况下以视觉方式呈现信息。
            /// pvParam 参数必须指向一个 BOOL 变量，若该功能打开则接收 TRUE，若关闭则接收 FALSE。
            /// 使用此值相当于调用 GetSystemMetrics (SM_SHOWSOUNDS)。这是建议的调用方式。
            /// </summary>
            SPI_GETSHOWSOUNDS = 0x0038,

            /// <summary>
            /// 设置 SoundSentry 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 SOUNDSENTRY 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(SOUNDSENTRY)。
            /// </summary>
            SPI_SETSHOWSOUNDS = 0x0039,

            /// <summary>
            /// 检索有关 StickyKeys 辅助功能的信息。pvParam 参数必须指向一个接收信息的 STICKYKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(STICKYKEYS)。
            /// </summary>
            SPI_GETSTICKYKEYS = 0x003A,

            /// <summary>
            /// 设置 StickyKeys 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 STICKYKEYS 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(STICKYKEYS)。
            /// </summary>
            SPI_SETSTICKYKEYS = 0x003B,

            /// <summary>
            /// 检索与辅助功能关联的超时期限的信息。pvParam 参数必须指向
            /// 一个接收信息的 ACCESSTIMEOUT 结构。将此结构的 cbSize 成员和 uiParam 参数
            /// 设置为 sizeof(ACCESSTIMEOUT)。
            /// </summary>
            SPI_GETACCESSTIMEOUT = 0x003C,

            /// <summary>
            /// 设置与辅助功能关联的超时期限。pvParam 参数必须指向一个包含新参数的 ACCESSTIMEOUT
            /// 结构。将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(ACCESSTIMEOUT)。
            /// </summary>
            SPI_SETACCESSTIMEOUT = 0x003D,

            //#if(WINVER >= 0x0400)
            /// <summary>
            /// Windows Me/98/95：检索有关 SerialKeys 辅助功能的信息。pvParam 参数必须指向
            /// 一个接收信息的 SERIALKEYS 结构。将此结构的 cbSize 成员和 uiParam 参数
            /// 设置为 sizeof(SERIALKEYS)。
            /// Windows Server 2003、Windows XP/2000/NT：不支持。用户通过控制面板控制此功能。
            /// </summary>
            SPI_GETSERIALKEYS = 0x003E,

            /// <summary>
            /// Windows Me/98/95：设置 SerialKeys 辅助功能的参数。pvParam 参数必须指向
            /// 一个包含新参数的 SERIALKEYS 结构。将此结构的 cbSize 成员和 uiParam 参数
            /// 设置为 sizeof(SERIALKEYS)。
            /// Windows Server 2003、Windows XP/2000/NT：不支持。用户通过控制面板控制此功能。
            /// </summary>
            SPI_SETSERIALKEYS = 0x003F,
            //#endif /* WINVER >= 0x0400 */

            /// <summary>
            /// 检索有关 SoundSentry 辅助功能的信息。pvParam 参数必须指向一个接收信息的 SOUNDSENTRY 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(SOUNDSENTRY)。
            /// </summary>
            SPI_GETSOUNDSENTRY = 0x0040,

            /// <summary>
            /// 设置 SoundSentry 辅助功能的参数。pvParam 参数必须指向一个包含新参数的 SOUNDSENTRY 结构。
            /// 将此结构的 cbSize 成员和 uiParam 参数设置为 sizeof(SOUNDSENTRY)。
            /// </summary>
            SPI_SETSOUNDSENTRY = 0x0041,

            //#if(_WIN32_WINNT >= 0x0400)
            /// <summary>
            /// 确定是否启用“对齐到默认按钮”功能。如果启用，鼠标光标会自动移动到
            /// 对话框的默认按钮（例如“确定”或“应用”）。pvParam 参数必须指向一个 BOOL 变量，
            /// 若该功能打开则接收 TRUE，若关闭则接收 FALSE。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETSNAPTODEFBUTTON = 0x005F,

            /// <summary>
            /// 启用或禁用“对齐到默认按钮”功能。如果启用，鼠标光标会自动移动到
            /// 对话框的默认按钮（例如“确定”或“应用”）。将 uiParam 参数设置为 TRUE 以启用该功能，或设置为 FALSE 以禁用。
            /// 应用程序在显示对话框时应使用 ShowWindow 函数，以便对话框管理器可以定位鼠标光标。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETSNAPTODEFBUTTON = 0x0060,
            //#endif /* _WIN32_WINNT >= 0x0400 */

            //#if (_WIN32_WINNT >= 0x0400) || (_WIN32_WINDOWS > 0x0400)
            /// <summary>
            /// 检索矩形的宽度（以像素为单位），鼠标指针必须停留在该矩形内，TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。pvParam 参数必须指向一个接收宽度的 UINT 变量。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETMOUSEHOVERWIDTH = 0x0062,

            /// <summary>
            /// 检索矩形的宽度（以像素为单位），鼠标指针必须停留在该矩形内，TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。pvParam 参数必须指向一个接收宽度的 UINT 变量。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETMOUSEHOVERWIDTH = 0x0063,

            /// <summary>
            /// 检索矩形的高度（以像素为单位），鼠标指针必须停留在该矩形内，TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。pvParam 参数必须指向一个接收高度的 UINT 变量。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETMOUSEHOVERHEIGHT = 0x0064,

            /// <summary>
            /// 设置矩形的高度（以像素为单位），鼠标指针必须停留在该矩形内，TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。将 uiParam 参数设置为新高度。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETMOUSEHOVERHEIGHT = 0x0065,

            /// <summary>
            /// 检索鼠标指针必须停留在悬停矩形内的时间（以毫秒为单位），TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。pvParam 参数必须指向一个接收该时间的 UINT 变量。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETMOUSEHOVERTIME = 0x0066,

            /// <summary>
            /// 设置鼠标指针必须停留在悬停矩形内的时间（以毫秒为单位），TrackMouseEvent
            /// 才会生成 WM_MOUSEHOVER 消息。仅当在调用 TrackMouseEvent 时在 dwHoverTime 参数中传入 HOVER_DEFAULT 时才会使用此值。将 uiParam 参数设置为新时间。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETMOUSEHOVERTIME = 0x0067,

            /// <summary>
            /// 检索旋转鼠标滚轮时滚动的行数。pvParam 参数必须指向
            /// 一个接收行数的 UINT 变量。默认值为 3。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETWHEELSCROLLLINES = 0x0068,

            /// <summary>
            /// 设置旋转鼠标滚轮时滚动的行数。行数由 uiParam 参数设置。
            /// 行数是未使用修饰键滚动鼠标滚轮时建议滚动的行数。
            /// 如果该数为 0，则不应发生滚动。如果滚动行数大于可见行数，
            /// 特别是如果为 WHEEL_PAGESCROLL（#定义为 UINT_MAX），则滚动操作应解释为
            /// 在滚动条的向下翻页或向上翻页区域单击一次。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETWHEELSCROLLLINES = 0x0069,

            /// <summary>
            /// 检索当鼠标光标位于子菜单项上时，系统在显示快捷菜单之前等待的时间（以毫秒为单位）。
            /// pvParam 参数必须指向一个接收延迟时间的 DWORD 变量。
            /// Windows 95：不支持。
            /// </summary>
            SPI_GETMENUSHOWDELAY = 0x006A,

            /// <summary>
            /// 将 uiParam 设置为当鼠标光标位于子菜单项上时，系统在显示快捷菜单之前等待的时间（以毫秒为单位）。
            /// 子菜单项。
            /// Windows 95：不支持。
            /// </summary>
            SPI_SETMENUSHOWDELAY = 0x006B,

            /// <summary>
            /// 确定 IME 状态窗口是否可见（按用户）。pvParam 参数必须指向一个 BOOL 变量，
            /// 若状态窗口可见则接收 TRUE，若不可见则接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETSHOWIMEUI = 0x006E,

            /// <summary>
            /// 设置 IME 状态窗口是否可见（按用户）。uiParam 参数指定 TRUE 表示打开，或 FALSE 表示关闭。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETSHOWIMEUI = 0x006F,
            //#endif

            //#if(WINVER >= 0x0500)
            /// <summary>
            /// 检索当前鼠标速度。鼠标速度根据鼠标移动的距离确定指针将移动多远。
            /// pvParam 参数必须指向一个整数，接收介于 1（最慢）和 20（最快）之间的值。
            /// 值 10 是默认值。最终用户可以使用鼠标控制面板应用程序设置该值，
            /// 或由应用程序使用 SPI_SETMOUSESPEED 设置。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETMOUSESPEED = 0x0070,

            /// <summary>
            /// 设置当前鼠标速度。pvParam 参数是介于 1（最慢）和 20（最快）之间的整数。值 10 是默认值。
            /// 此值通常使用鼠标控制面板应用程序设置。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETMOUSESPEED = 0x0071,

            /// <summary>
            /// 确定调用进程的窗口站上当前是否正在运行屏幕保护程序。
            /// pvParam 参数必须指向一个 BOOL 变量，若当前正在运行屏幕保护程序则接收 TRUE，否则接收 FALSE。
            /// 请注意，只有交互式窗口站 "WinSta0" 可以运行屏幕保护程序。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETSCREENSAVERRUNNING = 0x0072,

            /// <summary>
            /// 检索桌面墙纸的位图文件完整路径。pvParam 参数必须指向一个接收
            /// 以 null 结尾的路径字符串的缓冲区。将 uiParam 参数设置为 pvParam 缓冲区的大小（以字符为单位）。返回的字符串不会超过 MAX_PATH 个字符。如果没有桌面墙纸，则返回的字符串为空。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETDESKWALLPAPER = 0x0073,
            //#endif /* WINVER >= 0x0500 */

            //#if(WINVER >= 0x0500)
            /// <summary>
            /// 确定活动窗口跟踪（激活鼠标所在的窗口）是打开还是关闭。pvParam 参数必须指向
            /// 一个 BOOL 变量，打开时接收 TRUE，关闭时接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETACTIVEWINDOWTRACKING = 0x1000,

            /// <summary>
            /// 设置活动窗口跟踪（激活鼠标所在的窗口）为打开或关闭。将 pvParam 设置为 TRUE 表示打开，或 FALSE 表示关闭。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETACTIVEWINDOWTRACKING = 0x1001,

            /// <summary>
            /// 确定是否启用菜单动画功能。必须打开此总开关才能启用菜单动画效果。
            /// pvParam 参数必须指向一个 BOOL 变量，若启用动画则接收 TRUE，若禁用则接收 FALSE。
            /// 如果启用了动画，SPI_GETMENUFADE 指示菜单使用淡入淡出还是滑动动画。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETMENUANIMATION = 0x1002,

            /// <summary>
            /// 启用或禁用菜单动画。必须打开此总开关才能出现任何菜单动画。
            /// pvParam 参数是 BOOL 变量；将 pvParam 设置为 TRUE 以启用动画，设置为 FALSE 以禁用动画。
            /// 如果启用了动画，SPI_GETMENUFADE 指示菜单使用淡入淡出还是滑动动画。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETMENUANIMATION = 0x1003,

            /// <summary>
            /// 确定是否启用组合框的滑开效果。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETCOMBOBOXANIMATION = 0x1004,

            /// <summary>
            /// 启用或禁用组合框的滑开效果。将 pvParam 参数设置为 TRUE 以启用渐变效果，
            /// 或设置为 FALSE 以禁用它。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETCOMBOBOXANIMATION = 0x1005,

            /// <summary>
            /// 确定是否启用列表框的平滑滚动效果。pvParam 参数必须指向一个 BOOL 变量
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETLISTBOXSMOOTHSCROLLING = 0x1006,

            /// <summary>
            /// 启用或禁用列表框的平滑滚动效果。将 pvParam 参数设置为 TRUE 以启用平滑滚动效果，
            /// 或设置为 FALSE 以禁用它。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETLISTBOXSMOOTHSCROLLING = 0x1007,

            /// <summary>
            /// 确定是否启用窗口标题栏的渐变效果。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。有关渐变效果的更多信息，请参见 GetSysColor 函数。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETGRADIENTCAPTIONS = 0x1008,

            /// <summary>
            /// 启用或禁用窗口标题栏的渐变效果。将 pvParam 参数设置为 TRUE 以启用，或设置为 FALSE 以禁用。
            /// 仅当系统颜色深度超过 256 色时才能使用渐变效果。有关
            /// 渐变效果的更多信息，请参见 GetSysColor 函数。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETGRADIENTCAPTIONS = 0x1009,

            /// <summary>
            /// 确定菜单访问键是否始终带下划线。pvParam 参数必须指向一个 BOOL 变量，
            /// 若菜单访问键始终带下划线则接收 TRUE，若仅当菜单由键盘激活时才带下划线则接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETKEYBOARDCUES = 0x100A,

            /// <summary>
            /// 设置菜单访问键字母的下划线。pvParam 参数是 BOOL 变量。将 pvParam 设置为 TRUE 以始终为菜单
            /// 访问键添加下划线，或设置为 FALSE 以仅当菜单从键盘激活时为菜单访问键添加下划线。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETKEYBOARDCUES = 0x100B,

            /// <summary>
            /// 与 SPI_GETKEYBOARDCUES 相同。
            /// </summary>
            SPI_GETMENUUNDERLINES = SPI_GETKEYBOARDCUES,

            /// <summary>
            /// 与 SPI_SETKEYBOARDCUES 相同。
            /// </summary>
            SPI_SETMENUUNDERLINES = SPI_SETKEYBOARDCUES,

            /// <summary>
            /// 确定通过活动窗口跟踪激活的窗口是否将置于顶层。pvParam 参数必须指向
            /// 一个 BOOL 变量，打开时接收 TRUE，关闭时接收 FALSE。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETACTIVEWNDTRKZORDER = 0x100C,

            /// <summary>
            /// 确定通过活动窗口跟踪激活的窗口是否应置于顶层。将 pvParam 设置为 TRUE
            /// 表示打开，或 FALSE 表示关闭。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETACTIVEWNDTRKZORDER = 0x100D,

            /// <summary>
            /// 确定是否启用用户界面元素（例如菜单栏上的菜单名称）的热跟踪。pvParam 参数
            /// 必须指向一个 BOOL 变量，若启用则接收 TRUE，若禁用则接收 FALSE。
            /// 热跟踪意味着当光标移到某个项上时，该项会被突出显示但不会被选中。你可以查询此值来决定
            /// 是否在应用程序的用户界面中使用热跟踪。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETHOTTRACKING = 0x100E,

            /// <summary>
            /// 启用或禁用用户界面元素（例如菜单栏上的菜单名称）的热跟踪。将 pvParam 参数设置为 TRUE
            /// 以启用，或设置为 FALSE 以禁用。
            /// 热跟踪意味着当光标移到某个项上时，该项会被突出显示但不会被选中。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETHOTTRACKING = 0x100F,

            /// <summary>
            /// 确定是否启用菜单淡入淡出动画。pvParam 参数必须指向一个 BOOL 变量，
            /// 启用淡入淡出动画时接收 TRUE，禁用时接收 FALSE。如果禁用淡入淡出动画，菜单使用滑动动画。
            /// 除非启用了菜单动画，否则忽略此标志；你可以使用 SPI_SETMENUANIMATION 标志启用菜单动画。
            /// 有关更多信息，请参见 AnimateWindow。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETMENUFADE = 0x1012,

            /// <summary>
            /// 启用或禁用菜单淡入淡出动画。将 pvParam 设置为 TRUE 以启用菜单淡入淡出效果，或设置为 FALSE 以禁用。
            /// 如果禁用淡入淡出动画，菜单使用滑动动画。仅当系统颜色深度超过 256 色时，
            /// 才能使用菜单淡入淡出效果。除非同时设置了 SPI_MENUANIMATION，否则忽略此标志。有关更多信息，
            /// 请参见 AnimateWindow。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETMENUFADE = 0x1013,

            /// <summary>
            /// 确定是否启用选择淡出效果。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。
            /// 选择淡出效果使用户选择的菜单项在菜单关闭后仍短暂保留在屏幕上，
            /// 同时淡出。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETSELECTIONFADE = 0x1014,

            /// <summary>
            /// 将 pvParam 设置为 TRUE 以启用选择淡出效果，或设置为 FALSE 以禁用。
            /// 选择淡出效果使用户选择的菜单项在菜单关闭后仍短暂保留在屏幕上，
            /// 菜单关闭后。仅当系统颜色深度超过 256 色时才能使用选择淡出效果。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETSELECTIONFADE = 0x1015,

            /// <summary>
            /// 确定是否启用工具提示动画。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。如果启用了工具提示动画，SPI_GETTOOLTIPFADE 指示工具提示使用淡入淡出还是滑动动画。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETTOOLTIPANIMATION = 0x1016,

            /// <summary>
            /// 将 pvParam 设置为 TRUE 以启用工具提示动画，或设置为 FALSE 以禁用。如果启用，你可以使用 SPI_SETTOOLTIPFADE
            /// 指定淡入淡出或滑动动画。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETTOOLTIPANIMATION = 0x1017,

            /// <summary>
            /// 如果启用了 SPI_SETTOOLTIPANIMATION，SPI_GETTOOLTIPFADE 指示工具提示动画使用淡入淡出效果还是滑动效果。
            ///  pvParam 参数必须指向一个 BOOL 变量，淡入淡出动画接收 TRUE，滑动动画接收 FALSE。
            ///  有关滑动和淡入淡出效果的更多信息，请参见 AnimateWindow。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETTOOLTIPFADE = 0x1018,

            /// <summary>
            /// 如果启用了 SPI_SETTOOLTIPANIMATION 标志，请使用 SPI_SETTOOLTIPFADE 指示工具提示动画使用淡入淡出效果
            /// 还是滑动效果。将 pvParam 设置为 TRUE 表示淡入淡出动画，或 FALSE 表示滑动动画。仅当系统颜色深度超过 256 色时，
            /// 才能使用工具提示淡入淡出效果。有关滑动和淡入淡出效果的更多信息，
            /// 请参见 AnimateWindow 函数。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETTOOLTIPFADE = 0x1019,

            /// <summary>
            /// 确定光标周围是否有阴影。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用阴影则接收 TRUE，若禁用则接收 FALSE。仅当系统颜色深度超过 256 色时才会出现此效果。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETCURSORSHADOW = 0x101A,

            /// <summary>
            /// 启用或禁用光标周围的阴影。pvParam 参数是 BOOL 变量。将 pvParam 设置为 TRUE 以启用阴影，
            /// 或设置为 FALSE 以禁用阴影。仅当系统颜色深度超过 256 色时才会出现此效果。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETCURSORSHADOW = 0x101B,

            //#if(_WIN32_WINNT >= 0x0501)
            /// <summary>
            /// 检索鼠标声纳功能的状态。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，否则接收 FALSE。有关更多信息，请参见 MSDN 上的“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_GETMOUSESONAR = 0x101C,

            /// <summary>
            /// 打开或关闭声纳辅助功能。当用户按下并释放 CTRL 键时，此功能会在鼠标指针周围
            /// 短暂显示几个同心圆。pvParam 参数指定 TRUE 表示打开，FALSE 表示关闭。默认值为关闭。
            /// 有关更多信息，请参见“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_SETMOUSESONAR = 0x101D,

            /// <summary>
            /// 检索鼠标 ClickLock 功能的状态。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，否则接收 FALSE。有关更多信息，请参见“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_GETMOUSECLICKLOCK = 0x101E,

            /// <summary>
            /// 打开或关闭鼠标 ClickLock 辅助功能。此功能会暂时锁定主鼠标按钮，
            /// 当按下该按钮并按住由 SPI_SETMOUSECLICKLOCKTIME 指定的时间时。uiParam 参数指定
            /// TRUE 表示打开，
            /// 或 FALSE 表示关闭。默认值为关闭。有关更多信息，请参见 MSDN 上的“备注”和“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_SETMOUSECLICKLOCK = 0x101F,

            /// <summary>
            /// 检索鼠标消失功能的状态。pvParam 参数必须指向一个 BOOL 变量，
            /// 若启用则接收 TRUE，否则接收 FALSE。有关更多信息，请参见 MSDN 上的“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_GETMOUSEVANISH = 0x1020,

            /// <summary>
            /// 打开或关闭消失功能。当用户键入时，此功能会隐藏鼠标指针；当用户移动鼠标时，指针会重新出现。
            /// pvParam 参数指定 TRUE 表示打开，FALSE 表示关闭。默认值为关闭。
            /// 有关更多信息，请参见 MSDN 上的“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_SETMOUSEVANISH = 0x1021,

            /// <summary>
            /// 确定本机用户菜单是否具有平面菜单外观。pvParam 参数必须指向一个 BOOL 变量，
            /// 若设置了平面菜单外观则返回 TRUE，否则返回 FALSE。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETFLATMENU = 0x1022,

            /// <summary>
            /// 启用或禁用本机用户菜单的平面菜单外观。将 pvParam 设置为 TRUE 以启用平面菜单外观
            /// 或设置为 FALSE 以禁用它。
            /// 启用后，菜单栏使用 COLOR_MENUBAR 作为菜单栏背景，使用 COLOR_MENU 作为菜单弹出背景，使用 COLOR_MENUHILIGHT
            /// 作为当前菜单选择的填充色，并使用 COLOR_HILIGHT 作为当前菜单选择的轮廓色。
            /// 如果禁用，则使用与 Windows 2000 及更早版本相同的度量值和颜色绘制菜单。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETFLATMENU = 0x1023,

            /// <summary>
            /// 确定是否启用投影效果。pvParam 参数必须指向一个 BOOL 变量，若返回 TRUE
            /// 若启用则接收 TRUE，若禁用则接收 FALSE。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETDROPSHADOW = 0x1024,

            /// <summary>
            /// 启用或禁用投影效果。将 pvParam 设置为 TRUE 以启用投影效果，或设置为 FALSE 以禁用它。
            /// 窗口类样式中还必须包含 CS_DROPSHADOW。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETDROPSHADOW = 0x1025,

            /// <summary>
            /// 检索一个 BOOL，指示应用程序是否可以通过调用 SendInput 函数
            /// 模拟键盘或鼠标输入来重置屏幕保护程序的计时器。pvParam 参数必须指向一个 BOOL 变量，
            /// 若模拟输入将被阻止则接收 TRUE，否则接收 FALSE。
            /// </summary>
            SPI_GETBLOCKSENDINPUTRESETS = 0x1026,

            /// <summary>
            /// 确定应用程序是否可以通过调用 SendInput 函数模拟键盘或鼠标输入来重置屏幕保护程序的计时器。
            /// 如果屏幕保护程序不会被模拟输入停用，则 uiParam 参数指定 TRUE，
            /// 如果屏幕保护程序会被模拟输入停用，则指定 FALSE。
            /// </summary>
            SPI_SETBLOCKSENDINPUTRESETS = 0x1027,
            //#endif /* _WIN32_WINNT >= 0x0501 */

            /// <summary>
            /// 确定 UI 效果是启用还是禁用。pvParam 参数必须指向一个 BOOL 变量，
            /// 若所有 UI 效果均已启用则接收 TRUE，若已禁用则接收 FALSE。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETUIEFFECTS = 0x103E,

            /// <summary>
            /// 启用或禁用 UI 效果。将 pvParam 参数设置为 TRUE 以启用所有 UI 效果，或设置为 FALSE 以禁用所有 UI 效果。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETUIEFFECTS = 0x103F,

            /// <summary>
            /// 检索用户输入之后系统不允许应用程序强制自身进入前台的时间量（以毫秒为单位）。
            /// pvParam 参数必须指向一个接收该时间的 DWORD 变量。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETFOREGROUNDLOCKTIMEOUT = 0x2000,

            /// <summary>
            /// 设置用户输入之后系统不允许应用程序强制自身进入前台的时间量（以毫秒为单位）。
            /// 将 pvParam 设置为新的超时值。
            /// 调用线程必须能够更改前台窗口，否则调用失败。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETFOREGROUNDLOCKTIMEOUT = 0x2001,

            /// <summary>
            /// 检索活动窗口跟踪延迟（以毫秒为单位）。pvParam 参数必须指向一个接收时间的
            /// DWORD 变量。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETACTIVEWNDTRKTIMEOUT = 0x2002,

            /// <summary>
            /// 设置活动窗口跟踪延迟。将 pvParam 设置为在激活
            /// 鼠标指针下方的窗口之前要延迟的毫秒数。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETACTIVEWNDTRKTIMEOUT = 0x2003,

            /// <summary>
            /// 检索 SetForegroundWindow 在拒绝前台切换请求时使任务栏按钮闪烁的次数。
            /// pvParam 参数必须指向一个接收该值的 DWORD 变量。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_GETFOREGROUNDFLASHCOUNT = 0x2004,

            /// <summary>
            /// 设置 SetForegroundWindow 在拒绝前台切换请求时使任务栏按钮闪烁的次数。
            /// 将 pvParam 设置为闪烁次数。
            /// Windows NT、Windows 95：不支持此值。
            /// </summary>
            SPI_SETFOREGROUNDFLASHCOUNT = 0x2005,

            /// <summary>
            /// 检索编辑控件中插入符的宽度（以像素为单位）。pvParam 参数必须指向一个接收此值的 DWORD。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETCARETWIDTH = 0x2006,

            /// <summary>
            /// 设置编辑控件中插入符的宽度。将 pvParam 设置为所需宽度（以像素为单位）。默认值和最小值为 1。
            /// Windows NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETCARETWIDTH = 0x2007,

            //#if(_WIN32_WINNT >= 0x0501)
            /// <summary>
            /// 检索主鼠标按钮锁定之前的时间延迟。pvParam 参数必须指向一个接收时间延迟的 DWORD。
            /// 仅当 SPI_SETMOUSECLICKLOCK 设置为 TRUE 时才启用此功能。有关更多信息，请参见 MSDN 上的“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_GETMOUSECLICKLOCKTIME = 0x2008,

            /// <summary>
            /// 打开或关闭鼠标 ClickLock 辅助功能。此功能会暂时锁定主鼠标按钮，
            /// 当按下该按钮并按住由 SPI_SETMOUSECLICKLOCKTIME 指定的时间时。uiParam 参数
            /// 指定 TRUE 表示打开，或 FALSE 表示关闭。默认值为关闭。有关更多信息，请参见 MSDN 上的“备注”和“关于鼠标输入”。
            /// Windows 2000/NT、Windows 98/95：不支持此值。
            /// </summary>
            SPI_SETMOUSECLICKLOCKTIME = 0x2009,

            /// <summary>
            /// 检索字体平滑的类型。pvParam 参数必须指向一个接收信息的 UINT。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETFONTSMOOTHINGTYPE = 0x200A,

            /// <summary>
            /// 设置字体平滑类型。pvParam 参数指向一个 UINT，若使用标准抗锯齿则包含 FE_FONTSMOOTHINGSTANDARD，
            /// 若使用 ClearType 则包含 FE_FONTSMOOTHINGCLEARTYPE。默认值为 FE_FONTSMOOTHINGSTANDARD。
            /// 使用此选项时，必须将 fWinIni 参数设置为 SPIF_SENDWININICHANGE | SPIF_UPDATEINIFILE；否则
            /// SystemParametersInfo 会失败。
            /// </summary>
            SPI_SETFONTSMOOTHINGTYPE = 0x200B,

            /// <summary>
            /// 检索 ClearType™ 平滑中使用的对比度值。pvParam 参数必须指向一个接收信息的 UINT。
            /// 该变量用于接收信息。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETFONTSMOOTHINGCONTRAST = 0x200C,

            /// <summary>
            /// 设置 ClearType 平滑中使用的对比度值。pvParam 参数指向一个保存对比度值的 UINT。
            /// 有效的对比度值为 1000 到 2200。默认值为 1400。
            /// 使用此选项时，必须将 fWinIni 参数设置为 SPIF_SENDWININICHANGE | SPIF_UPDATEINIFILE；否则
            /// SystemParametersInfo 会失败。
            /// 还必须将 SPI_SETFONTSMOOTHINGTYPE 设置为 FE_FONTSMOOTHINGCLEARTYPE。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETFONTSMOOTHINGCONTRAST = 0x200D,

            /// <summary>
            /// 检索使用 DrawFocusRect 绘制的焦点矩形左右边缘的宽度（以像素为单位）。
            /// pvParam 参数必须指向一个 UINT。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETFOCUSBORDERWIDTH = 0x200E,

            /// <summary>
            /// 将使用 DrawFocusRect 绘制的焦点矩形左右边缘的高度设置为 pvParam 参数的值。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETFOCUSBORDERWIDTH = 0x200F,

            /// <summary>
            /// 检索使用 DrawFocusRect 绘制的焦点矩形上下边缘的高度（以像素为单位）。
            /// pvParam 参数必须指向一个 UINT。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_GETFOCUSBORDERHEIGHT = 0x2010,

            /// <summary>
            /// 将使用 DrawFocusRect 绘制的焦点矩形上下边缘的高度设置为 pvParam 参数的值。
            /// Windows 2000/NT、Windows Me/98/95：不支持此值。
            /// </summary>
            SPI_SETFOCUSBORDERHEIGHT = 0x2011,

            /// <summary>
            /// 未实现。
            /// </summary>
            SPI_GETFONTSMOOTHINGORIENTATION = 0x2012,

            /// <summary>
            /// 未实现。
            /// </summary>
            SPI_SETFONTSMOOTHINGORIENTATION = 0x2013,
        }
        #endregion // SPI

        [DllImport("user32.dll")]
        static extern int GetSystemMetrics(SystemMetric smIndex);

        /// <summary>
        /// 与 Windows API (User32.dll) 一起使用的标志：GetSystemMetrics(SystemMetric smIndex)
        ///  
        /// 此枚举和声明签名由 Gabriel T. Sharp 编写
        /// ai_productions@verizon.net 或 osirisgothra@hotmail.com
        /// 获取自 pinvoke.net，请贡献你的代码以支持该 wiki！
        /// </summary>
        public enum SystemMetric : int
        {
            /// <summary>
            /// 指定系统如何排列最小化窗口的标志。有关更多信息，请参见本主题中的“备注”部分。
            /// </summary>
            SM_ARRANGE = 56,

            /// <summary>
            /// 指定系统启动方式的值：
            /// 0 正常启动
            /// 1 故障安全启动
            /// 2 带网络启动的故障安全启动
            /// 故障安全启动（也称为安全启动、安全模式或干净启动）会绕过用户启动文件。
            /// </summary>
            SM_CLEANBOOT = 67,

            /// <summary>
            /// 桌面上的显示监视器数量。有关更多信息，请参见本主题中的“备注”部分。
            /// </summary>
            SM_CMONITORS = 80,

            /// <summary>
            /// 鼠标上的按钮数量，如果未安装鼠标则为零。
            /// </summary>
            SM_CMOUSEBUTTONS = 43,

            /// <summary>
            /// 窗口边框的宽度（以像素为单位）。对于具有 3-D 外观的窗口，这等效于 SM_CXEDGE 值。
            /// </summary>
            SM_CXBORDER = 5,

            /// <summary>
            /// 光标的宽度（以像素为单位）。系统无法创建其他大小的光标。
            /// </summary>
            SM_CXCURSOR = 13,

            /// <summary>
            /// 此值与 SM_CXFIXEDFRAME 相同。
            /// </summary>
            SM_CXDLGFRAME = 7,

            /// <summary>
            /// 双击序列中第一次单击位置周围矩形的宽度（以像素为单位）。，
            /// 第二次单击必须发生在由 SM_CXDOUBLECLK 和 SM_CYDOUBLECLK 定义的矩形内，系统才会
            /// 将两次单击视为双击。两次单击还必须在指定的时间内发生。
            /// 要设置双击矩形的宽度，请使用 SPI_SETDOUBLECLKWIDTH 调用 SystemParametersInfo。
            /// </summary>
            SM_CXDOUBLECLK = 36,

            /// <summary>
            /// 鼠标按下点两侧的像素数，鼠标指针在拖动操作开始之前可以移动这么多像素。
            /// 这使用户可以轻松地单击并释放鼠标按钮，而不会意外启动拖动操作。
            /// 如果此值为负，则将其从鼠标按下点的左侧减去，并加到其右侧。
            /// </summary>
            SM_CXDRAG = 68,

            /// <summary>
            /// 3-D 边框的宽度（以像素为单位）。此度量值是 SM_CXBORDER 的 3-D 对应项。
            /// </summary>
            SM_CXEDGE = 45,

            /// <summary>
            /// 具有标题但不可调整大小的窗口周围边框的厚度（以像素为单位）。
            /// SM_CXFIXEDFRAME 是水平边框的高度，SM_CYFIXEDFRAME 是垂直边框的宽度。
            /// 此值与 SM_CXDLGFRAME 相同。
            /// </summary>
            SM_CXFIXEDFRAME = 7,

            /// <summary>
            /// DrawFocusRect 绘制的焦点矩形左右边缘的宽度。
            /// 此值以像素为单位。
            /// Windows 2000：不支持此值。
            /// </summary>
            SM_CXFOCUSBORDER = 83,

            /// <summary>
            /// 此值与 SM_CXSIZEFRAME 相同。
            /// </summary>
            SM_CXFRAME = 32,

            /// <summary>
            /// 主显示监视器上全屏窗口客户区的宽度（以像素为单位）。
            /// 要获取屏幕上未被系统任务栏或应用程序桌面工具栏遮挡的部分的坐标，
            /// 请使用 SPI_GETWORKAREA 值调用 SystemParametersInfo 函数。
            /// </summary>
            SM_CXFULLSCREEN = 16,

            /// <summary>
            /// 水平滚动条上箭头位图的宽度（以像素为单位）。
            /// </summary>
            SM_CXHSCROLL = 21,

            /// <summary>
            /// 水平滚动条中滑块框的宽度（以像素为单位）。
            /// </summary>
            SM_CXHTHUMB = 10,

            /// <summary>
            /// 图标的默认宽度（以像素为单位）。LoadIcon 函数只能加载尺寸为
            /// SM_CXICON 和 SM_CYICON 所指定大小的图标。
            /// </summary>
            SM_CXICON = 11,

            /// <summary>
            /// 大图标视图中项的网格单元宽度（以像素为单位）。排列时，每个项都适合大小为
            /// SM_CXICONSPACING 乘 SM_CYICONSPACING 的矩形。此值始终大于或等于 SM_CXICON。
            /// </summary>
            SM_CXICONSPACING = 38,

            /// <summary>
            /// 主显示监视器上最大化顶层窗口的默认宽度（以像素为单位）。
            /// </summary>
            SM_CXMAXIMIZED = 61,

            /// <summary>
            /// 具有标题和调整大小边框的窗口的默认最大宽度（以像素为单位）。
            /// 此度量值指整个桌面。用户无法将窗口框架拖动到大于这些尺寸的大小。
            /// 窗口可以通过处理 WM_GETMINMAXINFO 消息来覆盖此值。
            /// </summary>
            SM_CXMAXTRACK = 59,

            /// <summary>
            /// 默认菜单复选标记位图的宽度（以像素为单位）。
            /// </summary>
            SM_CXMENUCHECK = 71,

            /// <summary>
            /// 菜单栏按钮的宽度（以像素为单位），例如多文档界面中使用的子窗口关闭按钮。
            /// </summary>
            SM_CXMENUSIZE = 54,

            /// <summary>
            /// 窗口的最小宽度（以像素为单位）。
            /// </summary>
            SM_CXMIN = 28,

            /// <summary>
            /// 最小化窗口的宽度（以像素为单位）。
            /// </summary>
            SM_CXMINIMIZED = 57,

            /// <summary>
            /// 最小化窗口的网格单元宽度（以像素为单位）。排列时，每个最小化窗口都适合此大小的矩形。
            /// 此值始终大于或等于 SM_CXMINIMIZED。
            /// </summary>
            SM_CXMINSPACING = 47,

            /// <summary>
            /// 窗口的最小跟踪宽度（以像素为单位）。用户无法将窗口框架拖动到小于这些尺寸的大小。
            /// 窗口可以通过处理 WM_GETMINMAXINFO 消息来覆盖此值。
            /// </summary>
            SM_CXMINTRACK = 34,

            /// <summary>
            /// 带标题窗口的边框填充量（以像素为单位）。Windows XP/2000：不支持此值。
            /// </summary>
            SM_CXPADDEDBORDER = 92,

            /// <summary>
            /// 主显示监视器屏幕的宽度（以像素为单位）。这与通过以下方式调用 
            /// GetDeviceCaps 获得的值相同：GetDeviceCaps( hdcPrimaryMonitor, HORZRES)。
            /// </summary>
            SM_CXSCREEN = 0,

            /// <summary>
            /// 窗口标题栏或标题栏中按钮的宽度（以像素为单位）。
            /// </summary>
            SM_CXSIZE = 30,

            /// <summary>
            /// 可调整大小的窗口周围调整大小边框的厚度（以像素为单位）。
            /// SM_CXSIZEFRAME 是水平边框的宽度，SM_CYSIZEFRAME 是垂直边框的高度。
            /// 此值与 SM_CXFRAME 相同。
            /// </summary>
            SM_CXSIZEFRAME = 32,

            /// <summary>
            /// 小图标的建议宽度（以像素为单位）。小图标通常出现在窗口标题栏和小图标视图中。
            /// </summary>
            SM_CXSMICON = 49,

            /// <summary>
            /// 小标题按钮的宽度（以像素为单位）。
            /// </summary>
            SM_CXSMSIZE = 52,

            /// <summary>
            /// 虚拟屏幕的宽度（以像素为单位）。虚拟屏幕是所有显示监视器的边界矩形。
            /// SM_XVIRTUALSCREEN 度量值是虚拟屏幕左侧的坐标。
            /// </summary>
            SM_CXVIRTUALSCREEN = 78,

            /// <summary>
            /// 垂直滚动条的宽度（以像素为单位）。
            /// </summary>
            SM_CXVSCROLL = 2,

            /// <summary>
            /// 窗口边框的高度（以像素为单位）。对于具有 3-D 外观的窗口，这等效于 SM_CYEDGE 值。
            /// </summary>
            SM_CYBORDER = 6,

            /// <summary>
            /// 标题栏区域的高度（以像素为单位）。
            /// </summary>
            SM_CYCAPTION = 4,

            /// <summary>
            /// 光标的高度（以像素为单位）。系统无法创建其他大小的光标。
            /// </summary>
            SM_CYCURSOR = 14,

            /// <summary>
            /// 此值与 SM_CYFIXEDFRAME 相同。
            /// </summary>
            SM_CYDLGFRAME = 8,

            /// <summary>
            /// 双击序列中第一次单击位置周围矩形的高度（以像素为单位）。
            /// 第二次单击必须发生在由 SM_CXDOUBLECLK 和 SM_CYDOUBLECLK 定义的矩形内，系统才会认为
            /// 两次单击是双击。两次单击还必须在指定的时间内发生。要设置双击矩形的
            /// 高度，请使用 SPI_SETDOUBLECLKHEIGHT 调用 SystemParametersInfo。
            /// </summary>
            SM_CYDOUBLECLK = 37,

            /// <summary>
            /// 鼠标按下点上下方的像素数，鼠标指针在拖动操作开始之前可以移动这么多像素。
            /// 这使用户可以轻松地单击并释放鼠标按钮，而不会意外启动拖动操作。
            /// 如果此值为负，则将其从鼠标按下点的上方减去，并加到其下方。
            /// </summary>
            SM_CYDRAG = 69,

            /// <summary>
            /// 3-D 边框的高度（以像素为单位）。这是 SM_CYBORDER 的 3-D 对应项。
            /// </summary>
            SM_CYEDGE = 46,

            /// <summary>
            /// 具有标题但不可调整大小的窗口周围边框的厚度（以像素为单位）。
            /// SM_CXFIXEDFRAME 是水平边框的高度，SM_CYFIXEDFRAME 是垂直边框的宽度。
            /// 此值与 SM_CYDLGFRAME 相同。
            /// </summary>
            SM_CYFIXEDFRAME = 8,

            /// <summary>
            /// DrawFocusRect 绘制的焦点矩形上下边缘的高度。
            /// 此值以像素为单位。
            /// Windows 2000：不支持此值。
            /// </summary>
            SM_CYFOCUSBORDER = 84,

            /// <summary>
            /// 此值与 SM_CYSIZEFRAME 相同。
            /// </summary>
            SM_CYFRAME = 33,

            /// <summary>
            /// 主显示监视器上全屏窗口客户区的高度（以像素为单位）。
            /// 要获取屏幕上未被系统任务栏或应用程序桌面工具栏遮挡的部分的坐标，
            /// 请使用 SPI_GETWORKAREA 值调用 SystemParametersInfo 函数。
            /// </summary>
            SM_CYFULLSCREEN = 17,

            /// <summary>
            /// 水平滚动条的高度（以像素为单位）。
            /// </summary>
            SM_CYHSCROLL = 3,

            /// <summary>
            /// 图标的默认高度（以像素为单位）。LoadIcon 函数只能加载尺寸为 SM_CXICON 和 SM_CYICON 的图标。
            /// </summary>
            SM_CYICON = 12,

            /// <summary>
            /// 大图标视图中项的网格单元高度（以像素为单位）。排列时，每个项都适合大小为
            /// SM_CXICONSPACING 乘 SM_CYICONSPACING 的矩形。此值始终大于或等于 SM_CYICON。
            /// </summary>
            SM_CYICONSPACING = 39,

            /// <summary>
            /// 对于双字节字符集版本的系统，这是屏幕底部汉字窗口的高度（以像素为单位）。
            /// </summary>
            SM_CYKANJIWINDOW = 18,

            /// <summary>
            /// 主显示监视器上最大化顶层窗口的默认高度（以像素为单位）。
            /// </summary>
            SM_CYMAXIMIZED = 62,

            /// <summary>
            /// 具有标题和调整大小边框的窗口的默认最大高度（以像素为单位）。此度量值指整个桌面。
            /// 用户无法将窗口框架拖动到大于这些尺寸的大小。窗口可以通过处理
            /// WM_GETMINMAXINFO 消息来覆盖此值。
            /// </summary>
            SM_CYMAXTRACK = 60,

            /// <summary>
            /// 单行菜单栏的高度（以像素为单位）。
            /// </summary>
            SM_CYMENU = 15,

            /// <summary>
            /// 默认菜单复选标记位图的高度（以像素为单位）。
            /// </summary>
            SM_CYMENUCHECK = 72,

            /// <summary>
            /// 菜单栏按钮的高度（以像素为单位），例如多文档界面中使用的子窗口关闭按钮。
            /// </summary>
            SM_CYMENUSIZE = 55,

            /// <summary>
            /// 窗口的最小高度（以像素为单位）。
            /// </summary>
            SM_CYMIN = 29,

            /// <summary>
            /// 最小化窗口的高度（以像素为单位）。
            /// </summary>
            SM_CYMINIMIZED = 58,

            /// <summary>
            /// 最小化窗口的网格单元高度（以像素为单位）。排列时，每个最小化窗口都适合此大小的矩形。
            /// 此值始终大于或等于 SM_CYMINIMIZED。
            /// </summary>
            SM_CYMINSPACING = 48,

            /// <summary>
            /// 窗口的最小跟踪高度（以像素为单位）。用户无法将窗口框架拖动到小于这些尺寸的大小。
            /// 窗口可以通过处理 WM_GETMINMAXINFO 消息来覆盖此值。
            /// </summary>
            SM_CYMINTRACK = 35,

            /// <summary>
            /// 主显示监视器屏幕的高度（以像素为单位）。这与通过以下方式调用 
            /// GetDeviceCaps 获得的值相同：GetDeviceCaps( hdcPrimaryMonitor, VERTRES)。
            /// </summary>
            SM_CYSCREEN = 1,

            /// <summary>
            /// 窗口标题栏或标题栏中按钮的高度（以像素为单位）。
            /// </summary>
            SM_CYSIZE = 31,

            /// <summary>
            /// 可调整大小的窗口周围调整大小边框的厚度（以像素为单位）。
            /// SM_CXSIZEFRAME 是水平边框的宽度，SM_CYSIZEFRAME 是垂直边框的高度。
            /// 此值与 SM_CYFRAME 相同。
            /// </summary>
            SM_CYSIZEFRAME = 33,

            /// <summary>
            /// 小标题的高度（以像素为单位）。
            /// </summary>
            SM_CYSMCAPTION = 51,

            /// <summary>
            /// 小图标的建议高度（以像素为单位）。小图标通常出现在窗口标题栏和小图标视图中。
            /// </summary>
            SM_CYSMICON = 50,

            /// <summary>
            /// 小标题按钮的高度（以像素为单位）。
            /// </summary>
            SM_CYSMSIZE = 53,

            /// <summary>
            /// 虚拟屏幕的高度（以像素为单位）。虚拟屏幕是所有显示监视器的边界矩形。
            /// SM_YVIRTUALSCREEN 度量值是虚拟屏幕顶部的坐标。
            /// </summary>
            SM_CYVIRTUALSCREEN = 79,

            /// <summary>
            /// 垂直滚动条上箭头位图的高度（以像素为单位）。
            /// </summary>
            SM_CYVSCROLL = 20,

            /// <summary>
            /// 垂直滚动条中滑块框的高度（以像素为单位）。
            /// </summary>
            SM_CYVTHUMB = 9,

            /// <summary>
            /// 如果 User32.dll 支持 DBCS，则为非零；否则为 0。
            /// </summary>
            SM_DBCSENABLED = 42,

            /// <summary>
            /// 如果安装了 User.exe 的调试版本，则为非零；否则为 0。
            /// </summary>
            SM_DEBUG = 22,

            /// <summary>
            /// 如果当前操作系统是 Windows 7 或 Windows Server 2008 R2 且 Tablet PC 输入
            /// 服务已启动，则为非零；否则为 0。返回值是一个位掩码，指定设备支持的数字化仪输入类型。
            /// 有关更多信息，请参见“备注”。
            /// Windows Server 2008、Windows Vista 和 Windows XP/2000：不支持此值。
            /// </summary>
            SM_DIGITIZER = 94,

            /// <summary>
            /// 如果输入法管理器/输入法编辑器功能已启用，则为非零；否则为 0。
            /// SM_IMMENABLED 指示系统是否准备好在 Unicode 应用程序上使用基于 Unicode 的 IME。
            /// 为确保与语言相关的 IME 正常工作，请检查 SM_DBCSENABLED 和系统 ANSI 代码页。
            /// 否则，ANSI 到 Unicode 的转换可能无法正确执行，或者某些组件（如字体
            /// 或注册表设置）可能不存在。
            /// </summary>
            SM_IMMENABLED = 82,

            /// <summary>
            /// 如果系统中有数字化仪，则为非零；否则为 0。SM_MAXIMUMTOUCHES 返回系统中每个数字化仪
            /// 支持的最大接触数的总最大值。如果系统只有单点触控数字化仪，
            /// 则返回值为 1。如果系统有多点触控数字化仪，则返回值是硬件可以提供的
            /// 同时接触数。Windows Server 2008、Windows Vista 和 Windows XP/2000：不支持此值。
            /// </summary>
            SM_MAXIMUMTOUCHES = 95,

            /// <summary>
            /// 如果当前操作系统是 Windows XP Media Center Edition，则为非零，否则为 0。
            /// </summary>
            SM_MEDIACENTER = 87,

            /// <summary>
            /// 如果下拉菜单与对应的菜单栏项右对齐，则为非零；如果菜单左对齐，则为 0。
            /// </summary>
            SM_MENUDROPALIGNMENT = 40,

            /// <summary>
            /// 如果系统支持希伯来语和阿拉伯语，则为非零，否则为 0。
            /// </summary>
            SM_MIDEASTENABLED = 74,

            /// <summary>
            /// 如果安装了鼠标，则为非零；否则为 0。由于支持虚拟鼠标以及
            /// 某些系统检测端口的存在而不是鼠标的存在，此值很少为零。
            /// </summary>
            SM_MOUSEPRESENT = 19,

            /// <summary>
            /// 如果安装了带水平滚轮的鼠标，则为非零；否则为 0。
            /// </summary>
            SM_MOUSEHORIZONTALWHEELPRESENT = 91,

            /// <summary>
            /// 如果安装了带垂直滚轮的鼠标，则为非零；否则为 0。
            /// </summary>
            SM_MOUSEWHEELPRESENT = 75,

            /// <summary>
            /// 如果存在网络，则设置最低有效位；否则清除该位。其他位保留供将来使用。
            /// </summary>
            SM_NETWORK = 63,

            /// <summary>
            /// 如果安装了 Microsoft Windows for Pen computing 扩展，则为非零；否则为零。
            /// </summary>
            SM_PENWINDOWS = 41,

            /// <summary>
            /// 此系统度量值在终端服务环境中用于确定当前终端服务器会话是否
            /// 正在被远程控制。如果当前会话正在被远程控制，则其值为非零；否则为 0。
            /// 你可以使用终端服务管理工具（例如终端服务管理器 (tsadmin.msc) 和 shadow.exe）来
            /// 控制远程会话。当会话正在被远程控制时，其他用户可以查看该会话的内容
            /// 并可能与其交互。
            /// </summary>
            SM_REMOTECONTROL = 0x2001,

            /// <summary>
            /// 此系统度量值在终端服务环境中使用。如果调用进程与终端服务
            /// 客户端会话关联，则返回值为非零。如果调用进程与终端服务控制台会话关联，
            /// 则返回值为 0。
            /// Windows Server 2003 和 Windows XP：控制台会话不一定是物理控制台。
            /// 有关更多信息，请参见 WTSGetActiveConsoleSessionId。
            /// </summary>
            SM_REMOTESESSION = 0x1000,

            /// <summary>
            /// 如果所有显示监视器具有相同的颜色格式，则为非零，否则为 0。两个显示器可以具有相同的位深度，
            /// 但颜色格式不同。例如，红色、绿色和蓝色像素可以使用不同数量的位进行编码，
            /// 或者这些位可以位于像素颜色值中的不同位置。
            /// </summary>
            SM_SAMEDISPLAYFORMAT = 81,

            /// <summary>
            /// 应忽略此系统度量值；它始终返回 0。
            /// </summary>
            SM_SECURE = 44,

            /// <summary>
            /// 如果系统是 Windows Server 2003 R2，则为内部版本号；否则为 0。
            /// </summary>
            SM_SERVERR2 = 89,

            /// <summary>
            /// 如果用户要求应用程序在原本仅以声音形式呈现信息的情况下以视觉方式呈现信息，
            /// 则为非零；否则为 0。
            /// </summary>
            SM_SHOWSOUNDS = 70,

            /// <summary>
            /// 如果当前会话正在关闭，则为非零；否则为 0。Windows 2000：不支持此值。
            /// </summary>
            SM_SHUTTINGDOWN = 0x2000,

            /// <summary>
            /// 如果计算机具有低端（慢速）处理器，则为非零；否则为 0。
            /// </summary>
            SM_SLOWMACHINE = 73,

            /// <summary>
            /// 如果当前操作系统是 Windows 7 Starter Edition、Windows Vista Starter 或 Windows XP Starter Edition，则为非零；否则为 0。
            /// </summary>
            SM_STARTER = 88,

            /// <summary>
            /// 如果鼠标左键和右键的含义已交换，则为非零；否则为 0。
            /// </summary>
            SM_SWAPBUTTON = 23,

            /// <summary>
            /// 如果当前操作系统是 Windows XP Tablet PC 版，或者当前操作系统是 Windows Vista
            /// 或 Windows 7 且 Tablet PC 输入服务已启动，则为非零；否则为 0。SM_DIGITIZER 设置指示
            /// 运行 Windows 7 或 Windows Server 2008 R2 的设备支持的数字化仪输入类型。有关更多信息，请参见“备注”。
            /// </summary>
            SM_TABLETPC = 86,

            /// <summary>
            /// 虚拟屏幕左侧的坐标。虚拟屏幕是所有显示监视器的边界矩形。
            /// SM_CXVIRTUALSCREEN 度量值是虚拟屏幕的宽度。
            /// </summary>
            SM_XVIRTUALSCREEN = 76,

            /// <summary>
            /// 虚拟屏幕顶部的坐标。虚拟屏幕是所有显示监视器的边界矩形。
            /// SM_CYVIRTUALSCREEN 度量值是虚拟屏幕的高度。
            /// </summary>
            SM_YVIRTUALSCREEN = 77,
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 4)]
        public class MONITORINFOEX
        {
            public int cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
            public RECT rcMonitor = new RECT();
            public RECT rcWork = new RECT();
            public int dwFlags = 0;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public char[] szDevice = new char[32];
        }

        [StructLayout(LayoutKind.Sequential)]
        public class COMRECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;

            public COMRECT()
            {
            }

            public COMRECT(System.Drawing.Rectangle r)
            {
                left = (int)r.X;
                top = (int)r.Y;
                right = (int)r.Right;
                bottom = (int)r.Bottom;
            }

            public COMRECT(int left, int top, int right, int bottom)
            {
                this.left = left;
                this.top = top;
                this.right = right;
                this.bottom = bottom;
            }
        }

        [Flags]
        public enum DisplayDeviceStateFlags : int
        {
            /// <summary>该设备是桌面的一部分。</summary>
            AttachedToDesktop = 0x1,

            MultiDriver = 0x2,

            /// <summary>该设备是桌面的一部分。</summary>
            PrimaryDevice = 0x4,

            /// <summary>
            /// 表示用于镜像远程控制或其他用途的应用程序绘制的伪设备。
            /// </summary>
            MirroringDriver = 0x8,

            /// <summary>该设备与 VGA 兼容。</summary>
            VGACompatible = 0x10,

            /// <summary>
            /// 该设备可移动；它不能是主显示器。
            /// </summary>
            Removable = 0x20,

            /// <summary>
            /// 该设备的显示模式多于其输出设备支持的数量。
            /// </summary>
            ModesPruned = 0x8000000,

            Remote = 0x4000000,
            Disconnect = 0x2000000
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DISPLAY_DEVICE
        {
            [MarshalAs(UnmanagedType.U4)]
            public int cb;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;

            [MarshalAs(UnmanagedType.U4)]
            public DisplayDeviceStateFlags StateFlags;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceID;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern IntPtr MonitorFromWindow(HandleRef handle, int flags);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern IntPtr MonitorFromPoint(POINT pt, int flags);

        [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Auto)]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool GetMonitorInfo(HandleRef hmonitor, [In, Out] MONITORINFOEX info);

        public delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lParam);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern bool EnumDisplayMonitors(HandleRef hdc, COMRECT rcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);


        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SystemParametersInfo(int nAction, int nParam, ref RECT rc, int nUpdate);

        public const int EDD_GET_DEVICE_INTERFACE_NAME = 0x00000001;

        #endregion //显示管理器
    }
#pragma warning restore CA1707, CA1401, CA1712
}
