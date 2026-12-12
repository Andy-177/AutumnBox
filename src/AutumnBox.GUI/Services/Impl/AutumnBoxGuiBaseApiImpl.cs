/*************************************************
** auth： zsh2401@163.com
** date:  2018/8/2 2:46:15 (UTC +8:00)
** desc： ...
*************************************************/
using System;
using AutumnBox.GUI.Views.Windows;
using AutumnBox.OpenFramework.Management;
using System.Reflection;
using AutumnBox.Basic.Device;
using AutumnBox.OpenFramework.Open.LKit;
using AutumnBox.Leafx.Container;
using AutumnBox.GUI.Util;
using AutumnBox.Leafx.Container.Support;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using AutumnBox.GUI.ViewModels;

namespace AutumnBox.GUI.Services.Impl
{
    [Component(Type = typeof(IBaseApi))]
    internal class AutumnBoxGuiBaseApiImpl : IBaseApi
    {

        public IDevice SelectedDevice
        {
            get
            {
                return this.GetComponent<IAdbDevicesManager>().SelectedDevice;
            }
            set
            {
                this.GetComponent<IAdbDevicesManager>().SelectedDevice = value;
            }
        }

        public Version Version
        {
            get
            {
                return Self.Version;
            }
        }

        public bool IsRunAsAdmin => Self.HaveAdminPermission;

        public bool IsDeveloperMode => this.GetComponent<ISettings>().DeveloperMode;

        public bool ShouldDisplayCmdWindow => false;

        public Version AutumnBoxLoggingVersion => VersionInfos.Logging;

        public Version AutumnBoxGUIVersion => VersionInfos.GUI;

        public Version AutumnBoxBasicVersion => VersionInfos.Basic;

        public IRegisterableLake GlobalLake => (IRegisterableLake)App.Current.Lake;

        public DirectoryInfo StorageDirectory => this.GetComponent<IStorageManager>().StorageDirectory;

        public DirectoryInfo TempDirectory => this.GetComponent<IStorageManager>().CacheDirectory;

        public IEnumerable<IDevice> ConnectedDevices => this.GetComponent<IAdbDevicesManager>().ConnectedDevices;

        public void ShowDebugUI()
        {
            new LogWindow().Show();
        }

        public void ShowMessage(string title, string msg)
        {
            var window = new MessageWindow()
            {
                MsgTitle = title,
                Message = msg,
            };
            ModalDialogHelper.ShowModal(window, App.Current.MainWindow);
        }

        public string GetCurrentLanguageCode()
        {
            return this.GetComponent<ILanguageManager>().Current.Code;
        }

        public dynamic GetMainWindow()
        {
            return App.Current.MainWindow;
        }

        public object GetResouce(string key)
        {
            return AppResourceHelper.Get(key);
        }


        public void Restart()
        {
            Self.Restart(false);
        }

        public void RestartAsAdmin()
        {
            Self.Restart(true);
        }

        public void RunOnUIThread(Action act)
        {
            Avalonia.Threading.Dispatcher.UIThread.Invoke(act);
        }

        public int DoChoice(string msg, string btnLeft = null, string btnRight = null, string btnCancel = null)
        {
            var window = new ChoiceWindow()
            {
                Message = msg
            };
            window.BtnLeft = btnLeft ?? window.BtnLeft;
            window.BtnCancel = btnCancel ?? window.BtnCancel;
            window.BtnRight = btnRight ?? window.BtnRight;
            ModalDialogHelper.ShowModal(window, App.Current.MainWindow);
            return window.ClickedBtn;
        }

        public void Shutdown()
        {
            App.Current.Shutdown();
        }

        public AutumnBoxGuiBaseApiImpl()
        {
            this.GetComponent<ILanguageManager>().LanguageChanged += (s, e) =>
            {
                LanguageChanged?.Invoke(this, new EventArgs());
            };
            this.GetComponent<IAdbDevicesManager>().ConnectedDevicesChanged += (s, e) =>
            {
                try
                {
                    this.ConnectedDeviceChanged?.Invoke(this, new EventArgs());
                }
                catch { }
            };
            this.GetComponent<IAdbDevicesManager>().DeviceSelectionChanged += (s, e) =>
            {
                try
                {
                    this.SelectedDeviceChanged?.Invoke(this, new EventArgs());
                }
                catch { }
            };
        }

        private static LoadingWindow? loadingWindow;

        public event EventHandler? LanguageChanged;

        public event EventHandler? SelectedDeviceChanged;

        public event EventHandler? ConnectedDeviceChanged;

        public event EventHandler Destorying
        {
            add
            {
                if (App.Current.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    desktop.Exit += (s, e) => value(s, new EventArgs());
                }
            }
            remove
            {
                //TO DO
            }
        }

        public void ShowLoadingUI()
        {
            if (loadingWindow != null) return;
            loadingWindow = new LoadingWindow();
            _ = loadingWindow.ShowDialog(App.Current.MainWindow);
        }
        public void CloseLoadingUI()
        {
            if (loadingWindow == null) return;
            loadingWindow.Close();
            loadingWindow = null;
        }


        public void PlayOk()
        {
            this.GetComponent<ISoundService>().PlayOK();
        }

        public void PlayErr()
        {
            throw new NotImplementedException();
        }

        public void LoadAssemblyToDomain(Assembly assembly)
        {
            AppDomain.CurrentDomain.Load(assembly.FullName);
        }

        public bool DoYN(string message, string btnYes, string btnNo)
        {
            var window = new YNWindow()
            {
                BtnYES = btnYes ?? "OpenFxBtnYes",
                BtnNO = btnNo ?? "OpenFxBtnNo",
                Message = message,
            };
            var dialogResult = ModalDialogHelper.ShowModal<bool>(window, App.Current.MainWindow);
            return dialogResult == true;
        }

        public bool InputNumber(string hint, int min, int max, out int result)
        {
            int tmp = 0;
            string _hint = AppResourceHelper.GetString(hint) ?? hint;
            _hint += $"({min}~{max})";
            var window = new InputWindow(_hint);
            window.InputCheck = (str) =>
            {
                if (int.TryParse(str, out tmp))
                {
                    return min <= tmp && tmp <= max;
                }
                else
                {
                    return false;
                }
            };
            var dialogResult = ModalDialogHelper.ShowModal<bool>(window, App.Current.MainWindow);
            result = tmp;
            return dialogResult == true;
        }

        public bool InputString(string hint, out string result)
        {
            string tmp = null;
            var window = new InputWindow(hint);
            window.InputCheck = (str) =>
            {
                tmp = str;
                return true;
            };
            var dialogResult = ModalDialogHelper.ShowModal<bool>(window, App.Current.MainWindow);
            result = tmp;
            return dialogResult == true;
        }

        public void SetResource(string key, object value)
        {
            App.Current.Resources[key] = value;
        }

        public void AddResource(string key, object value)
        {
            App.Current.Resources.Add(key, value);
        }

        public void ShowException(string title, string sketch, string exceptionMessage)
        {
            //this.GetComponent<INotificationManager>().Info($"{title}\n{exceptionMessage}");
            this.GetComponent<INotificationManager>().Warn($"{title}\n{exceptionMessage}");
            //new ExceptionWindow()
            //{
            //    MessageTitle = title,
            //    ExceptionMessage = exceptionMessage,
            //    Sketch = sketch,
            //    Owner = App.Current.MainWindow
            //}.Show();
        }

        public ILeafUI NewLeafUI()
        {
            return Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
            {
                return new LeafWindow().DataContext as ILeafUI;
            });
        }

        public object GetNewView(string viewId)
        {
            throw new NotSupportedException();
        }


        public void RefreshExtensionList()
        {
            this.GetComponent<IMessageBus>().SendMessage(Messages.REFRESH_EXTENSIONS_VIEW);
        }

        public void AppendPanel(object view, int priority)
        {
            this.GetComponent<ILeafCardManager>().Add(view, priority);
        }

        public void RemovePanel(object view)
        {
            this.GetComponent<ILeafCardManager>().Remove(view);
        }

        public void SetWindowBlur(IntPtr hWnd)
        {
            this.GetComponent<IAcrylicHelper>().SetWindowBlur(hWnd); ;
        }

        public void SendNotificationInfo(string msg)
        {
            this.GetComponent<INotificationManager>().Info(msg);
        }

        public void SendNotificationSuccess(string msg)
        {
            this.GetComponent<INotificationManager>().Success(msg);
        }

        public void SendNotificationWarn(string msg)
        {
            this.GetComponent<INotificationManager>().Warn(msg);
        }

        public Task<bool> SendNotificationAsk(string msg)
        {
            return this.GetComponent<INotificationManager>().Ask(msg);
        }

        public object UnstableInternalApiCall(string message, object arg = null)
        {
            switch (message)
            {
                case "show_donate_window":
                    this.GetComponent<IWindowManager>().Show("Donate");
                    break;
                case "open_command_line":
                    VMMainMenu.OpenShellMethod((string)arg);
                    break;
                default:
                    break;
            }
            return null;
        }
    }
}
