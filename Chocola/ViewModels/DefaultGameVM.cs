
using Chocola.Model;
using Chocola.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Chocola.ViewModels
{
    public class DefaultGameVM: ObservableRecipient
    {
        string docpath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        Launcher_Ini myini { get; set; }
        public DefaultGameVM()
        {
            StartGame = new AsyncRelayCommand(async () =>await start());
            myini = new Launcher_Ini($@"{docpath}/GSIConfig/Config/LauncherConfig.ini");
            StartServerGame = new RelayCommand<bool>(async (bo) =>
            {
                if (myini.IniReadValue("Server", "IP") == null || myini.IniReadValue("Server", "IP").Equals(""))
                {
                    TipWindow.Show(TextMap.Get("ProxyError"), TextMap.Get("MissingProxy"), Wpf.Ui.Controls.SymbolRegular.ErrorCircle24);
                    return;
                };
                //这并不是打开游戏哦
                await startAgument.ServerGo(bo,myini.GetAgument());
                //string a =  MyHttpClient.GetJson($@"https://ys.mihoyo.com/status/server");
            });
        }
        StartGame startAgument = new StartGame();
        public string LaunchBuild
        {
            get => myini.LaunchBuild;
            set { myini.LaunchBuild = value; OnPropertyChanged(); }
        }

        private async Task start()
        {
            var args = myini.GetAgument();
            string a = string.IsNullOrWhiteSpace(args.GamePath) ? "0" : await startAgument.GO(args);
            if (a == "1")
            {
                TipWindow.Show(TextMap.Get("Started"), TextMap.Get("StartedHelp"), Wpf.Ui.Controls.SymbolRegular.CheckmarkCircle24);
            }
            else
            {
                TipWindow.Show(TextMap.Get("StartError"), TextMap.Get("CheckPath"), Wpf.Ui.Controls.SymbolRegular.ErrorCircle24);
            };
        }

        public AsyncRelayCommand StartGame { get; private set; }

        public RelayCommand<bool> StartServerGame { get; private set; }
    }
}
