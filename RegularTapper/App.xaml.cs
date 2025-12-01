using System.Windows;

namespace RegularTapper
{
    public partial class App : Application
    {
        public App()
        {
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            System.AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogCrash(e.Exception);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e)
        {
            LogCrash(e.ExceptionObject as System.Exception);
        }

        private void LogCrash(System.Exception? ex)
        {
            if (ex == null) return;
            string logFile = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "crash_log.txt");
            string message = $"[{System.DateTime.Now}] CRASH: {ex.Message}\nStack Trace: {ex.StackTrace}\n\n";
            System.IO.File.AppendAllText(logFile, message);
            MessageBox.Show($"Application Crashed! Log saved to {logFile}\nError: {ex.Message}");
            Shutdown();
        }
    }
}
