using Lively.Models.Message;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Lively.Player.Wmf
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            this.SessionEnding += (s, a) =>
            {
                if (a.ReasonSessionEnding == ReasonSessionEnding.Shutdown || a.ReasonSessionEnding == ReasonSessionEnding.Logoff)
                {
                    //壁纸核心将处理关闭操作。
                    a.Cancel = true;
                }
            };
            SetupUnhandledExceptionLogging();
            MainWindow wnd = new MainWindow(e.Args);
            wnd.Show();
        }

        private void SetupUnhandledExceptionLogging()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                LogUnhandledException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");

            Dispatcher.UnhandledException += (s, e) =>
                LogUnhandledException(e.Exception, "Application.Current.DispatcherUnhandledException");

            TaskScheduler.UnobservedTaskException += (s, e) =>
                LogUnhandledException(e.Exception, "TaskScheduler.UnobservedTaskException");
        }

        private void LogUnhandledException(Exception exception, string source)
        {
            WriteToParent(new LivelyMessageConsole()
            {
                Category = ConsoleMessageType.error,
                Message = $"Unhandled error: {exception.Message}",
            });
        }

        public static void WriteToParent(IpcMessage obj)
        {
            Console.WriteLine(JsonConvert.SerializeObject(obj));
        }
    }
}
