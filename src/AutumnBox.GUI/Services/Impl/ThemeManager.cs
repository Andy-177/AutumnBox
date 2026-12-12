/*

* ==============================================================================
*
* Filename: ThemeManager
* Description: 
*
* Version: 1.0
* Created: 2020/3/14 15:37:36
* Compiler: Visual Studio 2019
*
* Author: zsh2401
*
* ==============================================================================
*/
using AutumnBox.GUI.Util;
using AutumnBox.Leafx.Container.Support;
using AutumnBox.Leafx.ObjectManagement;
using AutumnBox.Logging;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using System;

namespace AutumnBox.GUI.Services.Impl
{
    [Component(Type = typeof(IThemeManager))]
    sealed class ThemeManager : IThemeManager
    {
        public ThemeMode ThemeMode
        {
            get => _themeMode; set
            {
                _themeMode = value;
                Reload();
            }
        }
        ThemeMode _themeMode = ThemeMode.Light;

        private const int INDEX_OF_THEME = 2;

        private readonly ResourceDictionary LightTheme;
        private readonly ResourceDictionary DarkTheme;

        public ThemeManager(ISettings settings)
        {
            LightTheme = (ResourceDictionary)Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(
                new Uri("avares://AutumnBox.GUI/Resources/Themes/ThemeLight.axaml"), null);
            DarkTheme = (ResourceDictionary)Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(
                new Uri("avares://AutumnBox.GUI/Resources/Themes/ThemeDark.axaml"), null);
            _themeMode = settings.Theme;
        }
        public void Initialize()
        {
            ApplyTheme(LightTheme);
        }
        public void Reload()
        {
            var themeDictionary = ThemeMode switch
            {
                ThemeMode.Light => LightTheme,
                ThemeMode.Dark => DarkTheme,
                _ => LightTheme,
                //_ => ShouldUseDarkTheme() ? DarkTheme : LightTheme
            };
            ApplyTheme(themeDictionary);
        }
        private void ApplyTheme(ResourceDictionary themeDictionary)
        {
            App.Current.Resources.MergedDictionaries[INDEX_OF_THEME] = themeDictionary;
            App.Current.RequestedThemeVariant = themeDictionary == DarkTheme
                ? ThemeVariant.Dark
                : ThemeVariant.Light;
        }
        ~ThemeManager()
        {
            this.GetComponent<ISettings>().Theme = ThemeMode;
        }
        private bool ShouldUseDarkTheme()
        {
            int hour = DateTime.Now.Hour;
            return (hour > 18 || hour < 6);
        }
    }
}
