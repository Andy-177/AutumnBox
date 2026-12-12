/*
 *
 * ==============================================================================
 *
 * Filename: SystemInfo
 * Description: 
 *
 * Version: 1.0
 * Created: 2020/3/13 23:13:34
 *
 * ==============================================================================
 */
using System;

namespace AutumnBox.GUI.Services.Impl.Arcylic
{
    class SystemInfo
    {
        public static Lazy<Version> Version { get; private set; } = new Lazy<Version>(() => GetVersionInfo());

        internal static Version GetVersionInfo()
        {
            // .NET 的 Environment.OSVersion 通过 RtlGetVersion 返回真实系统版本(含 build 号),
            // 无需再读取注册表 CurrentBuild。
            var defaultVersion = System.Environment.OSVersion.Version;
            return new Version(defaultVersion.Major, defaultVersion.Minor, defaultVersion.Build);
        }

        /// <summary>
        /// 判断运行环境是否为Windows10+
        /// </summary>
        internal static bool IsWin10()
        {
            return Version.Value.Major == 10;
        }


        internal static bool IsWin7()
        {
            return Version.Value.Major == 6 && Version.Value.Minor == 1;
        }

        internal static bool IsWin8x()
        {
            return Version.Value.Major == 6 && (Version.Value.Minor == 2 || Version.Value.Minor == 3);
        }
    }
}
