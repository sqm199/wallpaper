using Linearstar.Windows.RawInput;
using Lively.Common.Helpers.Pinvoke;
using Lively.Models.Enums;
using System;
using System.Windows;
using System.Windows.Interop;

namespace Lively.Views.WindowMsg
{
    /// <summary>
    /// DirectX rawinput 钩子。
    /// 参考：https://docs.microsoft.com/en-us/windows/win32/inputdev/raw-input
    /// </summary>
    public partial class RawInputMsgWindow : Window
    {
        public InputForwardMode InputMode { get; private set; }
        //公共事件
        public event EventHandler<MouseRawArgs> MouseMoveRaw;
        public event EventHandler<MouseClickRawArgs> MouseDownRaw;
        public event EventHandler<MouseClickRawArgs> MouseUpRaw;
        public event EventHandler<KeyboardClickRawArgs> KeyboardClickRaw;

        public RawInputMsgWindow()
        {
            InitializeComponent();

            this.InputMode = InputForwardMode.mousekeyboard;
        }

        private void Window_SourceInitialized(object sender, EventArgs e)
        {
            var windowInteropHelper = new WindowInteropHelper(this);
            var hwnd = windowInteropHelper.Handle;

            switch (InputMode)
            {
                case InputForwardMode.off:
                    this.Close();
                    break;
                case InputForwardMode.mouse:
                    //ExInputSink 标志使其即使不在前台且异步时也能工作..
                    RawInputDevice.RegisterDevice(HidUsageAndPage.Mouse,
                        RawInputDeviceFlags.ExInputSink, hwnd);
                    break;
                case InputForwardMode.mousekeyboard:
                    RawInputDevice.RegisterDevice(HidUsageAndPage.Mouse,
                        RawInputDeviceFlags.ExInputSink, hwnd);
                    RawInputDevice.RegisterDevice(HidUsageAndPage.Keyboard,
                        RawInputDeviceFlags.ExInputSink, hwnd);
                    break;
            }

            HwndSource source = HwndSource.FromHwnd(hwnd);
            source.AddHook(Hook);
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            switch (InputMode)
            {
                case InputForwardMode.off:
                    break;
                case InputForwardMode.mouse:
                    RawInputDevice.UnregisterDevice(HidUsageAndPage.Mouse);
                    break;
                case InputForwardMode.mousekeyboard:
                    RawInputDevice.UnregisterDevice(HidUsageAndPage.Mouse);
                    RawInputDevice.UnregisterDevice(HidUsageAndPage.Keyboard);
                    break;
            }
        }

        protected IntPtr Hook(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam, ref bool handled)
        {
            // 可以通过处理 WM_INPUT 消息来读取输入。
            if (msg == (int)NativeMethods.WM.INPUT)
            {
                // 从 lParam 中存储的句柄创建 RawInputData。
                var data = RawInputData.FromHandle(lparam);

                //可以使用 Header.DeviceHandle 或仅使用 Device 来识别源设备。
                //var sourceDeviceHandle = data.Header.DeviceHandle;
                //var sourceDevice = data.Device;

                // data 将是 RawInputMouseData、RawInputKeyboardData 或 RawInputHidData 的实例。
                // 它们的属性中包含原始输入数据。
                switch (data)
                {
                    case RawInputMouseData mouse:
                        //RawInput 只提供相对鼠标移动值.. 
                        if (!NativeMethods.GetCursorPos(out NativeMethods.POINT P))
                        {
                            break;
                        }

                        switch (mouse.Mouse.Buttons)
                        {
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.LeftButtonDown:
                                {
                                    MouseDownRaw?.Invoke(this, new MouseClickRawArgs(P.X, P.Y, RawInputMouseBtn.left));
                                }
                                break;
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.LeftButtonUp:
                                {
                                    MouseUpRaw?.Invoke(this, new MouseClickRawArgs(P.X, P.Y, RawInputMouseBtn.left));
                                }
                                break;
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.RightButtonDown:
                                {
                                    MouseDownRaw?.Invoke(this, new MouseClickRawArgs(P.X, P.Y, RawInputMouseBtn.right));
                                }
                                break;
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.RightButtonUp:
                                {
                                    MouseUpRaw?.Invoke(this, new MouseClickRawArgs(P.X, P.Y, RawInputMouseBtn.right));
                                }
                                break;
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.None:
                                {
                                    MouseMoveRaw?.Invoke(this, new MouseRawArgs(P.X, P.Y));
                                }
                                break;
                            case Linearstar.Windows.RawInput.Native.RawMouseButtonFlags.MouseWheel:
                                {
                                    //已禁用，尚未测试。
                                    /*
                                    https://github.com/ivarboms/game-engine/blob/master/Input/RawInput.cpp
                                    鼠标滚轮增量以 120 的倍数表示。
                                    MSDN：增量被设置为 120，以便 Microsoft 或其他供应商能够构建
                                    更高分辨率的滚轮（无刻度的自由旋转滚轮）以在每次旋转时发送更多
                                    消息，但每条消息中的值更小。
                                    因此，该值会被转换为浮点数，以防鼠标滚轮
                                    报告的值不是 120，此时除以 120 会产生
                                    非常错误的值。
                                    更多信息：http://social.msdn.microsoft.com/forums/en-US/gametechnologiesgeneral/thread/1deb5f7e-95ee-40ac-84db-58d636f601c7/
                                    */

                                    /*
                                    // One wheel notch is represented as this delta (WHEEL_DELTA).
                                    const float oneNotch = 120;

                                    // Mouse wheel delta in multiples of WHEEL_DELTA (120).
                                    float mouseWheelDelta = mouse.Mouse.RawButtons;

                                    // Convert each notch from [-120, 120] to [-1, 1].
                                    mouseWheelDelta = mouseWheelDelta / oneNotch;

                                    MouseScrollSimulate(mouseWheelDelta);
                                    */
                                }
                                break;
                        }
                        break;
                    case RawInputKeyboardData keyboard:
                        {
                            KeyboardClickRaw?.Invoke(this,
                                new KeyboardClickRawArgs((int)keyboard.Keyboard.WindowMessage,
                                    (IntPtr)keyboard.Keyboard.VirutalKey,
                                    keyboard.Keyboard.ScanCode,
                                    (keyboard.Keyboard.Flags != Linearstar.Windows.RawInput.Native.RawKeyboardFlags.Up)));
                        }
                        break;
                }
            }
            return IntPtr.Zero;
        }
    }

    public enum RawInputMouseBtn
    {
        left,
        right
    }

    public class MouseRawArgs : EventArgs
    {
        public int X { get; }
        public int Y { get; }
        public MouseRawArgs(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public class MouseClickRawArgs : MouseRawArgs
    {
        public RawInputMouseBtn Button { get; }
        public MouseClickRawArgs(int x, int y, RawInputMouseBtn btn) : base(x, y)
        {
            Button = btn;
        }
    }

    public class KeyboardClickRawArgs : EventArgs
    {
        /// <summary>
        /// Windows 消息（WM_KEYDOWN、WM_KEYUP 等）
        /// </summary>
        public int WindowMessage { get; }

        /// <summary>
        /// 虚拟键码。
        /// </summary>
        public IntPtr VirtualKey { get; }

        /// <summary>
        /// 硬件扫描码。
        /// </summary>
        public int ScanCode { get; }

        /// <summary>
        /// 如果按键按下则为 true，按键抬起则为 false。
        /// </summary>
        public bool IsKeyDown { get; }

        public KeyboardClickRawArgs(int windowMessage, IntPtr virtualKey, int scanCode, bool isKeyDown)
        {
            WindowMessage = windowMessage;
            VirtualKey = virtualKey;
            ScanCode = scanCode;
            IsKeyDown = isKeyDown;
        }
    }
}
