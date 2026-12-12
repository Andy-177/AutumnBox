using AutumnBox.GUI.Resources.Languages;
using AutumnBox.GUI.Services.Impl.OS;
using AutumnBox.GUI.Util;
using AutumnBox.GUI.Util.Loader;
using AutumnBox.GUI.Views.Windows;
using AutumnBox.Leafx.Container;
using AutumnBox.Leafx.Container.Support;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using System;
using System.Threading;

namespace AutumnBox.GUI
{
    /// <summary>
    /// App 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        internal AbstractAppLoader AppLoader { get; }

        /// <summary>
        /// 获取全局湖对象
        /// </summary>
        public IRegisterableLake Lake { get; private set; }

        /// <summary>
        /// 获取当前的应用
        /// </summary>
#pragma warning disable CS8618 // 不可为 null 的字段未初始化。请考虑声明为可以为 null。
        public static new App Current { get; private set; }
#pragma warning restore CS8618 // 不可为 null 的字段未初始化。请考虑声明为可以为 null。

        /// <summary>
        /// 当前主窗口(启动阶段为启动窗口,加载完成后切换为主界面窗口)
        /// </summary>
        public Window? MainWindow { get; set; }

        /// <summary>
        /// 构造应用
        /// </summary>
        public App() : base()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
            Current = this;
            Thread.CurrentThread.Name = "Application Main Thread";
            AppLoader = new GeneralAppLoader();
            Lake = new SunsetLake();
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Exit += (s, e) => AppUnloader.Unload();
                var startupWindow = new StartupWindow();
                desktop.MainWindow = startupWindow;
                MainWindow = startupWindow;
                startupWindow.Show();
            }

#if DEBUG && STRICT_CHECK
            if (!Lang.FileCheck())
            {
                UserMessageBox.Show(null,
                    "Language File Error! See details in debug output!",
                    "Error!",
                    UserMessageBoxButtons.OK);
                Shutdown(1);
            }
#endif
            ScanComponents();
#pragma warning disable CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
            AppLoader.LoadAsync();
#pragma warning restore CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
            base.OnFrameworkInitializationCompleted();
        }

        /// <summary>
        /// 关闭应用(Avalonia 的 Application 无 Shutdown 方法,转发到桌面生命周期)
        /// </summary>
        public void Shutdown(int exitCode = 0)
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Shutdown(exitCode);
            }
        }

        private void ScanComponents()
        {
            new ClassComponentsLoader(
            "AutumnBox.GUI.Services.Impl", Lake).Do();
        }
    }
}
