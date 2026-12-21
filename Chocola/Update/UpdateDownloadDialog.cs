using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Controls;

namespace Chocola.Update
{
    public class UpdateDownloadDialog
    {
        private static Window td;
        private static ProgressBar progressBar;

        public static void ShowDialog(string packageUrl)
        {
            td = new Window
            {
                Title = TextMap.Get("Downloading"),
                Width = 420,
                Height = 150,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(new TextBlock
            {
                Text = TextMap.Get("Package"),
                Margin = new Thickness(0, 0, 0, 12)
            });

            progressBar = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Height = 18,
                Margin = new Thickness(0, 0, 0, 12)
            };
            panel.Children.Add(progressBar);

            Button cancelButton = new Button
            {
                Content = TextMap.Get("Cancel"),
                Width = 90,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            cancelButton.Click += (sender, e) => td.Close();
            panel.Children.Add(cancelButton);
            td.Content = panel;
            td.Closing += new CancelEventHandler(tdDownload_Closing);

            if (!Directory.Exists(AppContext.BaseDirectory + "\\Updates"))
            {
                Directory.CreateDirectory(AppContext.BaseDirectory + "\\Updates");
            }

            client.DownloadProgressChanged += new DownloadProgressChangedEventHandler(client_DownloadProgressChanged);
            client.DownloadFileCompleted += new AsyncCompletedEventHandler(client_DownloadFileCompleted);
            client.DownloadFileAsync(new Uri(packageUrl), AppContext.BaseDirectory + "\\Updates\\Update");

            td.ShowDialog();
        }

        private static WebClient client = new WebClient();

        static void tdDownload_Closing(object sender, CancelEventArgs e)
        {
            if (client.IsBusy)
                client.CancelAsync();
        }

        static void client_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Error == null && !e.Cancelled)
            {
                Process.Start(new ProcessStartInfo(Environment.ProcessPath)
                {
                    Arguments = "--apply-update " + Environment.ProcessId,
                    WorkingDirectory = AppContext.BaseDirectory,
                    UseShellExecute = true
                });

                Application.Current.Shutdown();
                td.Close();
            }
            else if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message, TextMap.Get("DownloadFailed"), MessageBoxButton.OK, MessageBoxImage.Error);
                td.Close();
            }
        }

        static void client_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
        }
    }
}
