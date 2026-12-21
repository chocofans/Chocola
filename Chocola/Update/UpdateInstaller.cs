using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;

namespace Chocola.Update
{
    public static class UpdateInstaller
    {
        public static bool IsUpdateProcess(string[] args)
        {
            return args.Length == 2 && args[0] == "--apply-update";
        }

        public static async Task ApplyUpdateAsync(string[] args)
        {
            try
            {
                int processId = int.Parse(args[1]);
                await Task.Run(() =>
                {
                    try
                    {
                        Process.GetProcessById(processId).WaitForExit();
                    }
                    catch (ArgumentException)
                    {
                    }
                });

                Services.UpdateFiles(AppContext.BaseDirectory);
                Process.Start(new ProcessStartInfo(Environment.ProcessPath)
                {
                    WorkingDirectory = AppContext.BaseDirectory,
                    UseShellExecute = true
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, TextMap.Get("UpdateFailed"), MessageBoxButton.OK, MessageBoxImage.Error);
                Process.Start(new ProcessStartInfo(Environment.ProcessPath)
                {
                    WorkingDirectory = AppContext.BaseDirectory,
                    UseShellExecute = true
                });
            }
            finally
            {
                Application.Current.Shutdown();
            }
        }
    }
}
