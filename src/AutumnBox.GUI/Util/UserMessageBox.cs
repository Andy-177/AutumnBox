using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System;

namespace AutumnBox.GUI.Util
{
    public enum UserMessageBoxButtons
    {
        OK,
        YesNo,
        YesNoCancel
    }

    public enum UserMessageBoxResult
    {
        None,
        OK,
        Yes,
        No,
        Cancel
    }

    /// <summary>
    /// Avalonia 消息框(替代 WPF MessageBox):由原生 Avalonia 控件构成的模态对话框,
    /// 同步阻塞调用(内部使用 ModalDialogHelper 的嵌套泵)。
    /// </summary>
    public static class UserMessageBox
    {
        public static UserMessageBoxResult Show(Window? owner, string message, string caption, UserMessageBoxButtons buttons = UserMessageBoxButtons.OK)
        {
            var window = new Window
            {
                Title = caption,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                MinWidth = 300,
                MaxWidth = 560
            };
            var result = UserMessageBoxResult.None;
            var panel = new StackPanel
            {
                Margin = new Avalonia.Thickness(16),
                Spacing = 14
            };
            panel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap
            });
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            };
            void AddButton(string content, UserMessageBoxResult value, bool isDefault = false, bool isCancel = false)
            {
                var button = new Button
                {
                    Content = content,
                    MinWidth = 76,
                    IsDefault = isDefault,
                    IsCancel = isCancel
                };
                button.Click += (s, e) =>
                {
                    result = value;
                    window.Close(value);
                };
                buttonPanel.Children.Add(button);
            }

            string Localized(string key, string fallback)
            {
                try
                {
                    return App.Current?.Resources.TryGetResource(key, null, out var value) == true
                        ? value?.ToString() ?? fallback
                        : fallback;
                }
                catch
                {
                    return fallback;
                }
            }

            switch (buttons)
            {
                case UserMessageBoxButtons.YesNo:
                    AddButton(Localized("OpenFxBtnYes", "Yes"), UserMessageBoxResult.Yes, isDefault: true);
                    AddButton(Localized("OpenFxBtnNo", "No"), UserMessageBoxResult.No, isCancel: true);
                    break;
                case UserMessageBoxButtons.YesNoCancel:
                    AddButton(Localized("OpenFxBtnYes", "Yes"), UserMessageBoxResult.Yes, isDefault: true);
                    AddButton(Localized("OpenFxBtnNo", "No"), UserMessageBoxResult.No);
                    AddButton(Localized("OpenFxBtnCancel", "Cancel"), UserMessageBoxResult.Cancel, isCancel: true);
                    break;
                default:
                    AddButton("OK", UserMessageBoxResult.OK, isDefault: true);
                    break;
            }
            panel.Children.Add(buttonPanel);
            window.Content = panel;
            ModalDialogHelper.ShowModal<UserMessageBoxResult>(window, owner ?? App.Current?.MainWindow);
            return result;
        }
    }
}
