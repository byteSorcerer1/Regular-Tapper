using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace RegularTapper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // --- Global Keyboard Hook Constants ---
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;

        // --- Window Styles for Click-Through ---
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int GWL_EXSTYLE = -20;

        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private static MainWindow? _instance;
        private static bool _isClickThrough = true;

        // --- Sound ---


        // --- Config ---
        public class AppConfig
        {
            public double Top { get; set; } = 100;
            public double Left { get; set; } = 100;
            public double Width { get; set; } = 500;
            public double Height { get; set; } = 500;
        }

        private const string ConfigFile = "config.json";

        private void Log(string message)
        {
            try
            {
                System.IO.File.AppendAllText("debug_log.txt", $"[{DateTime.Now}] {message}\n");
            }
            catch { }
        }

        public MainWindow()
        {
            Log("MainWindow Constructor Started");
            InitializeComponent();
            _instance = this;
            LoadConfig(); 

            this.Loaded += MainWindow_Loaded;
            this.Closed += MainWindow_Closed;
            this.MouseLeftButtonDown += (s, e) => 
            { 
                if (!_isClickThrough && e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) 
                {
                    try { DragMove(); } catch { }
                }
            };

            // Debug Resources
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            string[] resources = assembly.GetManifestResourceNames();
            Log($"Found Resources: {string.Join(", ", resources)}");



            // Load Images - WPF handles this automatically via XAML if BuildAction is Resource
            // But we are setting them in code for the toggle logic? 
            try
            {
                LeftPaw.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/left.png"));
                RightPaw.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/right.png"));
                Log("Images Loaded");
            }
            catch (Exception ex) { Log($"Image Error: {ex.Message}"); }
        }

        private void LoadConfig()
        {
            try
            {
                if (System.IO.File.Exists(ConfigFile))
                {
                    string json = System.IO.File.ReadAllText(ConfigFile);
                    var config = System.Text.Json.JsonSerializer.Deserialize<AppConfig>(json);
                    if (config != null)
                    {
                        this.Top = config.Top;
                        this.Left = config.Left;
                        this.Width = config.Width;
                        this.Height = config.Height;
                    }
                }
            }
            catch { /* Ignore config errors */ }
        }

        private void SaveConfig()
        {
            try
            {
                var config = new AppConfig
                {
                    Top = this.Top,
                    Left = this.Left,
                    Width = this.Width,
                    Height = this.Height
                };
                string json = System.Text.Json.JsonSerializer.Serialize(config);
                System.IO.File.WriteAllText(ConfigFile, json);
            }
            catch { /* Ignore config errors */ }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            SetClickThrough(true);
        }

        private void SetClickThrough(bool enable)
        {
            _isClickThrough = enable;
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);

            if (enable)
            {
                SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT);
            }
            else
            {
                SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle & ~WS_EX_TRANSPARENT);
            }
            this.Topmost = true;
        }

        public void ToggleClickThrough()
        {
            SetClickThrough(!_isClickThrough);
            if (_isClickThrough)
            {
                WindowBorder.BorderThickness = new Thickness(0);
                ResizeGrip.Visibility = Visibility.Hidden;
            }
        }

        public void ToggleEditMode()
        {
            if (_isClickThrough)
            {
                SetClickThrough(false);
            }

            if (ResizeGrip.Visibility == Visibility.Visible)
            {
                WindowBorder.BorderThickness = new Thickness(0);
                ResizeGrip.Visibility = Visibility.Hidden;
            }
            else
            {
                WindowBorder.BorderThickness = new Thickness(2);
                ResizeGrip.Visibility = Visibility.Visible;
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _hookID = SetHook(_proc);
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            SaveConfig();
            UnhookWindowsHookEx(_hookID);
        }

        // --- Resize Logic ---
        private void ResizeGrip_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                e.Handled = true;
                ReleaseCapture();
                SendMessage(new WindowInteropHelper(this).Handle, WM_NCLBUTTONDOWN, HT_BOTTOMRIGHT, 0);
            }
        }

        // --- Hook Logic ---

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule? curModule = curProcess.MainModule)
            {
                if (curModule == null) return IntPtr.Zero;
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                int vkCode = Marshal.ReadInt32(lParam);

                if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                {
                    bool ctrl = (GetKeyState(0x11) & 0x8000) != 0;
                    bool shift = (GetKeyState(0x10) & 0x8000) != 0;

                    if (vkCode == 0x4C && ctrl && shift)
                    {
                        Application.Current.Dispatcher.Invoke(() => _instance?.ToggleClickThrough());
                    }
                    else if (vkCode == 0x45 && ctrl && shift)
                    {
                         Application.Current.Dispatcher.Invoke(() => _instance?.ToggleEditMode());
                    }

                    Application.Current.Dispatcher.Invoke(() => _instance?.HandleKeyDown(vkCode));
                }
                else if (msg == WM_KEYUP || msg == WM_SYSKEYUP)
                {
                    Application.Current.Dispatcher.Invoke(() => _instance?.HandleKeyUp(vkCode));
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        // --- Input Handling ---

        private bool _useLeftPaw = false;

        private void HandleKeyDown(int vkCode)
        {


            _useLeftPaw = !_useLeftPaw;

            if (_useLeftPaw)
            {
                LeftPaw.Visibility = Visibility.Visible;
                RightPaw.Visibility = Visibility.Hidden;
            }
            else
            {
                RightPaw.Visibility = Visibility.Visible;
                LeftPaw.Visibility = Visibility.Hidden;
            }
        }

        private void HandleKeyUp(int vkCode)
        {
            // No action on KeyUp to prevent flickering
        }

        // --- P/Invoke Signatures ---

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_BOTTOMRIGHT = 17;

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook,
            LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);
    }
}
