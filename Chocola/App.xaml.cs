using Chocola.Model;
using Chocola.Utils;
using Chocola.Update;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Chocola
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain currentDomain = AppDomain.CurrentDomain;
            // 当前作用域出现未捕获异常时，使用MyHandler函数响应事件
            //currentDomain.UnhandledException += new UnhandledExceptionEventHandler(MyHandler);
            if (UpdateInstaller.IsUpdateProcess(e.Args))
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                StartupUri = null;
                base.OnStartup(e);
                _ = UpdateInstaller.ApplyUpdateAsync(e.Args);
                return;
            }

    #if chocola_debug
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
    #endif

            base.OnStartup(e);
        }

        


        static void MyHandler(object sender, UnhandledExceptionEventArgs args)
        {
            Exception e = (Exception)args.ExceptionObject;
            Console.WriteLine("UnHandled Exception Caught : " + e.Message);
            Console.WriteLine("Runtime terminating: {0}", args.IsTerminating);
            MessageBox.Show(e.Message + "\n" + e.StackTrace, "程序崩溃了,已生成日志：err.log！");
            System.IO.File.WriteAllText("err.log", e.Message + e.StackTrace);

        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                if(StartGame.Controller != null)
                {
                    ProxyController.Stop();
                }
            }
            catch (Exception){ Console.Write(e.ApplicationExitCode); }
            base.OnExit(e);
        }
    }
}
