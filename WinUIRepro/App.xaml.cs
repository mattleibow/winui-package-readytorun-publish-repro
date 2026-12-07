namespace WinUIRepro;

public partial class App : Microsoft.UI.Xaml.Application
{
    private Microsoft.UI.Xaml.Window? window;

    public App() => InitializeComponent();

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        window = new Microsoft.UI.Xaml.Window { Title = "WinUI restore repro" };
        window.Activate();
    }
}
