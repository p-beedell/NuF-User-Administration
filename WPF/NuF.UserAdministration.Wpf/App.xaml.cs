using System.Globalization;
using System.Windows;

namespace NuF.UserAdministration.Wpf;

public partial class App : Application
{
    public App()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}

