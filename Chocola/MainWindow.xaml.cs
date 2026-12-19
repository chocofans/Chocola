#define chocola_debug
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
 *     Version 0.12.05 : 2026/12/17 : 添加更新历史. CDebug函数
 *     Version 1.4.5   : 2022/06/16 : WPF版本迁移前的最后一个提交
 */

namespace Chocola
{
    public partial class MainWindow : Window
    {
        internal const string CurVersion = "0.12.21";
        internal const string CurVersionExt = CurVersion + ".0";

        public static Window win { get; set; }
        public MainWindow()
        {
            InitializeComponent();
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

            myini = new Launcher_Ini($@"{Resource.docpath}/GSIConfig/Config/LauncherConfig.ini");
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
        //private static int CDebugEff = 0; //每块玻璃面板

        public static void SwitchDebugInfo()
        {
            //if ((CDebugDisplay) && (CDebugEff < 128)) return;
            //if ((!CDebugDisplay) && (CDebugEff > 128)) return;

            CDebugDisplay = !CDebugDisplay;
        }

        public static bool IsDebugMode()
        {
            return CDebugDisplay;
        }
    #endif
    }
}
