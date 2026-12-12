using AutumnBox.GUI.Util;
using AutumnBox.GUI.Views.Windows;
using AutumnBox.Leafx.Container.Support;
using Avalonia.Controls;
using System;

namespace AutumnBox.GUI.Services.Impl
{
    [Component(Type = typeof(IWindowManager))]
    class WindowManager : LoggingObject, IWindowManager
    {
        public Window MainWindow => App.Current.MainWindow;

        /// <summary>
        /// 创建窗口
        /// </summary>
        /// <param name="windowName"></param>
        /// <param name="args"></param>
        /// <exception cref="Exception">窗口未找到</exception>
        /// <returns></returns>
        public Window CreateWindow(string windowName, params object[] args)
        {
            if (Type.GetType("AutumnBox.GUI.Views.Windows." + windowName + "Window") is Type type
                &&
                Activator.CreateInstance(type, args) is Window win)
            {
                if (type == typeof(LogEasyWindow) || type == typeof(LogWindow))
                {
                    App.Current.MainWindow.Closed += (s, e) =>
                    {
                        try
                        {
                            win.Close();
                        }
                        catch { }
                    };
                }
                return win;
            }
            else
            {
                throw new Exception("Window not found");
            }
        }

        public void Show(string windowName)
        {
            var win = CreateWindow(windowName);
            if (win is LogWindow || win is LogEasyWindow)
            {
                win.Show();
            }
            else
            {
                win.Show(App.Current.MainWindow);
            }
        }

        public void ShowDialog(string windowName)
        {
            ModalDialogHelper.ShowModal(CreateWindow(windowName), App.Current.MainWindow);
        }
    }
}
