using System.Globalization;

namespace NuF_User_Administration
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.

			// Set default culture for all threads in this AppDomain
			CultureInfo culture = new CultureInfo("de-DE");
			CultureInfo.DefaultThreadCurrentCulture = culture;
			CultureInfo.DefaultThreadCurrentUICulture = culture;

            ApplicationConfiguration.Initialize();
            Application.Run(new mainForm());
        }
    }
}