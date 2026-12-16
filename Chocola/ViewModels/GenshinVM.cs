
using Chocola.Model;
using Chocola.Properties;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Chocola.ViewModels
{
    public class GenshinVM: ObservableRecipient
    {
        public GenshinVM()
        {
            IsActive = true;
            GoToSetting = new RelayCommand(() =>
            {
                
            });

            myini = new Launcher_Ini($@"{Resource.docpath}/GSIConfig/Config/LauncherConfig.ini");

            
        }





        public Launcher_Ini myini { get; set; }

        public RelayCommand GoToSetting { get; set; }


    }
}
