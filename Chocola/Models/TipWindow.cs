using System.Collections.Generic;
using System.Windows;
using SymbolRegular = Wpf.Ui.Controls.SymbolRegular;
using Window = System.Windows.Window;

namespace Chocola.Models
{
    public partial class TipWindow : Window
    {
        static readonly Queue<(string Title, string Body, SymbolRegular Icon)> pending = new();
        static TipWindow current;

        private TipWindow()
        {
            InitializeComponent();
            var area = SystemParameters.WorkArea;
            Left = area.Right - Width - 10;
            Top = area.Bottom - Height - 10;
        }

        public static void Show(string title, string subtitle, SymbolRegular icon)
        {
            Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                pending.Enqueue((title, subtitle, icon));
                if (current == null) ShowNext();
            });
        }

        static void ShowNext()
        {
            if (Application.Current?.MainWindow is not MainWindow launcher || !launcher.IsLoaded)
            {
                pending.Clear();
                return;
            }
            if (!pending.TryDequeue(out var item)) return;

            current = new TipWindow();
            current.NoticeTitle.Text = item.Title;
            current.NoticeBody.Text = item.Body;
            current.NoticeIcon.Symbol = item.Icon;
            launcher.Closed += current.LauncherClosed;
            current.Closed += (sender, e) =>
            {
                launcher.Closed -= current.LauncherClosed;
                current = null;
                ShowNext();
            };
            ((Window)current).Show();
        }

        void LauncherClosed(object sender, System.EventArgs e)
        {
            pending.Clear();
            Close();
        }

        void NotificationCompleted(object sender, System.EventArgs e) => Close();
    }
}
