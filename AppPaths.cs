using System.IO;
using System.Windows.Forms;

namespace MONITOR
{
    /// <summary>
    /// Пути к каталогам ресурсов и пользовательским файлам приложения.
    /// </summary>
    internal static class AppPaths
    {
        internal const string BatteryAssetsFolder = "assets\\battery";
        internal const string ScreenshotsFolder = "screenshots";

        internal static string BatteryAssetsDirectory =>
            Path.Combine(Application.StartupPath, BatteryAssetsFolder);

        internal static string EnsureScreenshotsDirectory()
        {
            string screenshotsDir = Path.Combine(Application.StartupPath, ScreenshotsFolder);
            if (!Directory.Exists(screenshotsDir))
            {
                Directory.CreateDirectory(screenshotsDir);
            }

            return screenshotsDir;
        }
    }
}
