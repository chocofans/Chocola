using Chocola.Model;
using Chocola.Utils;
using Chocola.Update;
using Chocola.ViewModels;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using Wpf.Ui.Appearance;

/*  [MainWindow.xaml 的交互逻辑] by BlameTwo
 *  [更新历史]
 *     Version 0.15.02 : 2026/12/26 : 版本功能『CB02』
 *     Version 0.14.74 : 2026/12/24 : 音乐播放器功能
 *     Version 0.13.45 : 2026/12/20 : 版本号
 *     Version 0.12.05 : 2026/12/17 : 添加更新历史. CDebug函数
 *     Version 1.4.5   : 2022/06/16 : WPF版本迁移前的最后一个提交
 */

namespace Chocola
{
    public partial class MainWindow : Window
    {
        internal const string CurVersion = "0.15.30"; //ChocolaVersion
        internal const string CurVersionExt = CurVersion + ".0"; //  某些实现需要这样做

        public static Window win { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            var player = new Utils.MusicPlayer();
            MusicPlayer.DataContext = player;
            Closed += (_, _) => player.Dispose();
            Tag = "v" + CurVersion;
            Title = "Chocola " + Tag;
            //过滤证书
            ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, error) =>
            {
                return error == SslPolicyErrors.None;
            };


            this.DataContext = new MainWinVM();
            Loaded += MainWindow_Loaded;
            Loaded += MainWindow_UpdateCheck;
            Loaded += MainWindow_Opened;
            win = this;

    #if chocola_debug
            SwitchDebugInfo();
            Closed += (sender, e) => CompositionTarget.Rendering -= DebugProc;
    #endif

            myini = new Launcher_Ini($@"{Resource.docpath}/GSIConfig/Config/LauncherConfig.ini");
        }

        internal async Task GameStarted(int pid)
        {
            bool hide = myini.IniReadValue("MyLanucherConfig", "HideLauncher") == "True";
            bool show = myini.IniReadValue("MyLanucherConfig", "ShowLauncher") == "True";
            if (!IsLoaded || (!hide && !show)) return;

            var minimize = (Storyboard)Resources["WindowMinimizeAnim"];
            if (hide) minimize.Begin(this, true);
            if (!show) return;

            try
            {
                using var game = System.Diagnostics.Process.GetProcessById(pid);
                await game.WaitForExitAsync();
            }
            catch (ArgumentException)
            {
                //游戏可能已经退出
            }

            if (!IsLoaded) return;
            //有时候游戏退得快，最小化动画还没放完
            if (hide) minimize.Remove(this);
            WindowState = WindowState.Normal;
        }

        private void MinimizeCompleted(object sender, System.EventArgs e) => WindowState = WindowState.Minimized;
        private void CloseCompleted(object sender, System.EventArgs e) => Close();

        private void MainWindow_StateChanged(object sender, System.EventArgs e)
        {
            if (WindowState == WindowState.Normal) ((Storyboard)Resources["窗口还原动画"]).Begin(this);
        }

        Launcher_Ini myini { get; set; }
        string Themes = "";
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ApplicationThemeManager.Changed += Theme_Changed;    //Window11
            string IsMica = "";
            var ismaica = System.Convert.ToBoolean(myini.IniReadValue("Style", "IsMica"));

            switch (myini.IniReadValue("Style", "Theme"))
            {
                case "Auto":
                    Themes = "Auto";
                    break;
                case "Dark":
                    Themes = "Dark";
                    break;
                case "Light":
                    Themes = "Light";
                    break;
            }
            if (ismaica == true)
            {
                //这一段是专门对于Win11，且开启Mica特效
                ApplicationThemeManager.Apply(
                        Themes == "Dark" ? ApplicationTheme.Dark : ApplicationTheme.Light,
                        Wpf.Ui.Controls.WindowBackdropType.None, true);
                RestoreTransparency();
                return;
            }
            else
            {
                if (Themes == "Auto")
                    Wpf.Ui.Appearance.SystemThemeWatcher.Watch(this, Wpf.Ui.Controls.WindowBackdropType.None, true);
                else
                {
                    ApplicationThemeManager.Apply(
                        Themes == "Dark" ? ApplicationTheme.Dark : ApplicationTheme.Light,
                        Wpf.Ui.Controls.WindowBackdropType.None, true);
                }

                RestoreTransparency();
                BackImage.Opacity = double.Parse(myini.IniReadValue("Style", "Tran"));
                WindowBlur.Radius = double.Parse(myini.IniReadValue("Style", "Blur"));
                if (WindowBlur.Radius == 0) BackImage.Effect = null;
                try
                {
                    var bitmap = new BitmapImage(new Uri(myini.IniReadValue("Style", "BackImage")));
                    bitmap.DecodePixelHeight = 1000;
                    bitmap.DecodePixelWidth = 1000;
                    BackImage.Source = bitmap;
                }
                catch (Exception)
                {
                }
                Console.WriteLine("完成启动器启动。");
            }
        }

        private async void MainWindow_UpdateCheck(object sender, RoutedEventArgs e)
        {
            if (myini.IniReadValue("Chocola", "EnableUpdates") == "False")
                return;

            Services.CleanOldFiles();
            UpdateInfo updateInfo = await Task.Run(() => Services.CheckForUpdates());
            if (updateInfo.Version != null && updateInfo.Description != null)
            {
                UpdateDialog.ShowDialog(updateInfo);
            }
        }

        private void MainWindow_Opened(object sender, RoutedEventArgs e)
        {
            MyNavigation.Navigate(typeof(Chocola.Pages.DefaultGame));
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            MyNavigation.Navigate(typeof(Chocola.Pages.SettingApp));
        }

        private void Theme_Changed(ApplicationTheme currentTheme, Color systemAccent)
        {
            Dispatcher.InvokeAsync(RestoreTransparency);
        }

        private void RestoreTransparency()
        {
            Background = Brushes.Transparent;
            if (PresentationSource.FromVisual(this) is System.Windows.Interop.HwndSource source)
                source.CompositionTarget.BackgroundColor = Colors.Transparent;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            this.Show();
        }

    #if chocola_debug
        private static bool CDebugDisplay = false;
        private static int CDebugFPS = 0;
        private static double CDebugMem = 0;
        //private static int CDebugEff = 0; //每块玻璃面板

        private int CDebugFrame = 0;
        private long CDebugTime = 0;
        private TimeSpan CDebugLast = TimeSpan.MinValue;

        public static void SwitchDebugInfo()
        {
            //if ((CDebugDisplay) && (CDebugEff < 128)) return;
            //if ((!CDebugDisplay) && (CDebugEff > 128)) return;

            CDebugDisplay = !CDebugDisplay;

            if (win is MainWindow wnd)
            {
                if (CDebugDisplay)
                {
                    wnd.CDebugFrame = 0;
                    wnd.CDebugTime = Environment.TickCount64;
                    wnd.CDebugLast = TimeSpan.MinValue;
                    wnd.DebugInfo.Visibility = Visibility.Visible;
                    CompositionTarget.Rendering += wnd.DebugProc;
                }
                else
                {
                    CompositionTarget.Rendering -= wnd.DebugProc;
                    wnd.DebugInfo.Visibility = Visibility.Collapsed;
                }
            }
        }

        public static bool IsDebugMode()
        {
            return CDebugDisplay;
        }

        private void DebugProc(object sender, System.EventArgs e)
        {
            TimeSpan time = ((RenderingEventArgs)e).RenderingTime;

            if (CDebugLast == time) return;

            CDebugLast = time;
            CDebugFrame++;

            long now = Environment.TickCount64;
            long diff = now - CDebugTime;

            if (diff < 1000) return;

            CDebugFPS   = (int)Math.Round(CDebugFrame * 1000.0 / diff);
            CDebugMem   = Environment.WorkingSet / 1048576.0;
            CDebugFrame = 0;
            CDebugTime  = now;

            DebugDraw();
        }

        /// <summary>
        /// 
        /// </summary>
        private void DebugDraw()
        {
            DebugMem.Text = CDebugMem.ToString("F1") + " MB";
            DebugFPS.Text = CDebugFPS.ToString();

            DebugMem.FontSize = CDebugMem >= 500 ? 18 : 14;

            //其配色方案与《原神》开发版本相似
            if      (CDebugMem >= 500) DebugMem.Foreground = Brushes.HotPink;
            else if (CDebugMem >= 300) DebugMem.Foreground = Brushes.Red;
            else if (CDebugMem >= 215) DebugMem.Foreground = Brushes.Orange;
            else if (CDebugMem >= 125) DebugMem.Foreground = Brushes.Yellow;
            else if (CDebugMem >= 90)  DebugMem.Foreground = Brushes.Lime;
            else if (CDebugMem >= 60)  DebugMem.Foreground = Brushes.LightSkyBlue;
            else                       DebugMem.Foreground = Brushes.DodgerBlue;

            if      (CDebugFPS >= 45) DebugFPS.Foreground = Brushes.Lime;
            else if (CDebugFPS >= 38) DebugFPS.Foreground = Brushes.Yellow;
            else if (CDebugFPS >= 32) DebugFPS.Foreground = Brushes.Orange;
            else if (CDebugFPS >= 25) DebugFPS.Foreground = Brushes.Red;
            else                      DebugFPS.Foreground = Brushes.HotPink;
        }
    #endif
    }
}
