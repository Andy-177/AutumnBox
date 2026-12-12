/*************************************************
** auth： zsh2401@163.com
** date:  2018/9/10 19:33:53 (UTC +8:00)
** desc： ...
*************************************************/
using AutumnBox.GUI.Views.Windows;
using AutumnBox.Leafx.Container;
using AutumnBox.Logging;
using Avalonia.Threading;
using System;
using System.Linq;

namespace AutumnBox.GUI.Util
{
    static class FatalHandler
    {
        private readonly static string[] blockListForExceptionSource = {
            "PresentationCore",
            "Avalonia.Base",
            "Avalonia.Controls",
            "Avalonia.Markup.Xaml"
        };
        private static bool blocked = false;
        public static void Current_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (blocked) return;
            blocked = true;
            var logger = LoggerFactory.Auto(nameof(FatalHandler));
            string src = e.Exception.Source;
            if (blockListForExceptionSource.Contains(src))
            {
                logger.Warn("UI framework internal error", e.Exception);
                return;
            }
            string n = Environment.NewLine;
            string exstr =
                $"AutumnBox Exception {DateTime.Now.ToString("MM/dd/yyyy    HH:mm:ss")}{n}{n}" +
                $"Exception:{n}{e.Exception.ToString()}{n}{n}" +
                $"Message:{n}{e.Exception.Message}{n}{n}" +
                $"Source:{n}{e.Exception.Source}{n}{n}" +
                $"Inner:{n}{e.Exception.InnerException?.ToString() ?? "None"}{n}";

            try { logger.Warn(exstr); } catch { }
            ShowErrorToUser(exstr);
            e.Handled = true;
            AppUnloader.Unload();
            App.Current.Shutdown(1);
        }
        private static void ShowErrorToUser(string exstr)
        {
            switch (System.Threading.Thread.CurrentThread.CurrentCulture.Name)
            {
                case "zh-CN":
                case "zh-TW":
                case "zh-SG":
                case "zh-HK":
                    UserMessageBox.Show(null,
                            $"发生未知的严重错误,请将logs文件夹压缩后发送给开发者鸵{Environment.NewLine}" +
                            $"如果没有logs,请与开发者联系{Environment.NewLine}" +
                             $"邮箱/QQ: zsh2401@163.com{Environment.NewLine}",
                            "AutumnBox 提示",
                        UserMessageBoxButtons.OK);
                    break;
                default:
                    UserMessageBox.Show(null,
                         $"AutumnBox was failed on running{Environment.NewLine}" +
                        $"Please compress the logs folder and send it to zsh2401@163.com",
                        "Unknow Exception",
                    UserMessageBoxButtons.OK);
                    break;
            }
        }
    }
}
