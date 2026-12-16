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
                string.Format("Latest version: {0}, current version: {1}\n\n{2}", info.Version, VersionInfo.Core, info.Description),
                "An update for Chocola is available", //Chocola 有更新可用
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (result == MessageBoxResult.Yes)
            {
                UpdateDownloadDialog.ShowDialog(info.PackageUrl);
            }
        }
    }
}
