
using Chocola.EventArgs;
using Chocola.Model;
using Chocola.Models;
using Chocola.UserControls;
using Chocola.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chocola.ViewModels
{
    public class DefaultServerVM: ObservableRecipient, IRecipient<ProxyEvnetArgs>,IRecipient<ServerStuatePorxy>
    {
        public DefaultServerVM()
        {
            IsActive = true;
            myini = new Launcher_Ini($@"{docpath}/GSIConfig/Config/LauncherConfig.ini");
            var cfgpath = myini.IniReadValue("MyLanucherConfig", "ProxyPath");
            //if (File.Exists)
            ProxyJson xml = new ProxyJson(cfgpath);
            AddServer = new AsyncRelayCommand(async () =>
            {
                var add = new AddServer();
                await add.ShowDialogAsync();
            });
            Loaded = new RelayCommand(() =>
            {
                _Lists = xml.ServerProfiles;
            });
            Unloaded = new RelayCommand(() =>
            {
                xml.SaveProfiles();
            });
            CloseProxy = new RelayCommand(() =>
            {
                //在本体发送消息，就直接调用方法
                Receive(new ServerStuatePorxy() { State = ServerStuate.Stop, Message = TextMap.Get("Stop"), Proxy = null });
            });
            Start = new RelayCommand(async () =>
            {
                StartGame startAgument = new StartGame();
                string a = await startAgument.GO(myini.GetAgument());
                if (a == "1")
                {
                    TipWindow.Show(TextMap.Get("Started"), TextMap.Get("StartedHelp"), Wpf.Ui.Controls.SymbolRegular.CheckmarkCircle24);
                }
                else
                {
                    TipWindow.Show(TextMap.Get("StartError"), TextMap.Get("CheckPath"), Wpf.Ui.Controls.SymbolRegular.ErrorCircle24);
                };
            });
        }
        ProxyController Proxy { get; set; }
        string docpath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        Launcher_Ini myini { get; set; }

        private ObservableCollection<ProxyArgs> Lists;

        public ObservableCollection<ProxyArgs> _Lists
        {
            get => Lists;
            set => SetProperty(ref Lists, value);
        }


        public AsyncRelayCommand AddServer { get; set; }
        public RelayCommand Loaded { get; set; }
        public RelayCommand Unloaded { get; set; }
        public RelayCommand Start { get; set; }

        private bool DialogShow;

        public bool _DialogShow
        {
            get => DialogShow;
            set => SetProperty(ref DialogShow, value);
        }


        /// <summary>
        /// 处理消息
        /// </summary>
        /// <param name="message">消息</param>
        public void Receive(ProxyEvnetArgs message)
        {
            switch (message.Stuate)
            {
                case XmlProxy.Add:
                    _Lists.Add(message.Proxy);
                    break;
                case XmlProxy.Remove:
                    _Lists.Remove(message.Proxy);
                    break;
                case XmlProxy.Updata:
                    //暂时不实现
                    break;
            }
        }


        public RelayCommand CloseProxy { get; set; }

        /// <summary>
        /// 服务器状态
        /// </summary>
        /// <param name="message">服务器状态</param>
        public async void Receive(ServerStuatePorxy message)
        {
            switch (message.State)
            {
                case ServerStuate.Runing:
                    {
                        //这里重启一下服务器
                        ProxyController.port = myini.IniReadValue("MyLanucherConfig", "Port");
                        ProxyController.fakeHost = message.Proxy.Host;
                        if (await MyHttpClient.GetJson($@"https://{message.Proxy.Host}/status/server") != null)
                        {
                            ProxyController.Start();
                            _DialogShow = true;
                            (System.Windows.Application.Current.MainWindow as MainWindow).Title = TextMap.Get("ServiceConnected");
                            TipWindow.Show(TextMap.Get("ProxyStarted"), TextMap.Get("Contact"), Wpf.Ui.Controls.SymbolRegular.CalendarMail16);
                            break;
                        };
                        TipWindow.Show(TextMap.Get("ServerError"), TextMap.Get("Retry"), Wpf.Ui.Controls.SymbolRegular.ErrorCircle24);
                        break;
                    }
                case ServerStuate.Stop:
                    {
                        //服务器停滞状态
                        _DialogShow = false;
                        ProxyController.Stop();
                        Proxy = null;
                        (System.Windows.Application.Current.MainWindow as MainWindow).Title = TextMap.Get("Disconnected");
                        break;
                    }
                case ServerStuate.Pause:
                    {

                        (System.Windows.Application.Current.MainWindow as MainWindow).Title = TextMap.Get("Unknown");
                        //服务器未知状态
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
