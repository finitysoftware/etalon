using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Etalon.WpfDemo.ViewModels;

namespace Etalon.WpfDemo;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Bindings format and parse numbers in the user's culture, as the quantities themselves do; WPF's own default is en-US.
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement), new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

        new MainWindow { DataContext = new ShellViewModel() }.Show();
    }
}
