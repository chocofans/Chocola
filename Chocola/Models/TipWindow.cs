using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chocola.Models
{
    public static class TipWindow
    {
        public static void Show(string title, string subtitle, Wpf.Ui.Controls.SymbolRegular icon)
        {
            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;

            if (mainWindow is null)
            {
                return;
            }

            var snackbar = new Wpf.Ui.Controls.Snackbar(mainWindow.WindowTitler)
            {
                Title = title,
                Content = subtitle,
                Icon = new Wpf.Ui.Controls.SymbolIcon(icon),
                IsCloseButtonEnabled = true,
                Timeout = TimeSpan.FromSeconds(5)
            };

            snackbar.Show();
        }
    }
}
