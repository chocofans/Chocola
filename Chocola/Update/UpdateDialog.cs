using System.Windows;

namespace Chocola.Update
{
    public class UpdateDialog
    {
        private static UpdateInfo info;

        public static void ShowDialog(UpdateInfo updateInfo)
        {
            info = updateInfo;
            MessageBoxResult result = MessageBox.Show(
                string.Format(TextMap.Get("Versions"), info.Version, VersionInfo.Core, info.Description),
                TextMap.Get("UpdateAvailable"), //Chocola 有更新可用
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (result == MessageBoxResult.Yes)
            {
                UpdateDownloadDialog.ShowDialog(info.PackageUrl);
            }
        }
    }
}
