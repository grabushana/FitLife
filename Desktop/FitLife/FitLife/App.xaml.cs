using FitLife.ViewModels;
namespace FitLife;

public partial class App : Application
{
    public static PocetnaViewModel PocetnaViewModel { get; } = new PocetnaViewModel();

    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
        MainPage.BindingContext = PocetnaViewModel;
    }

    protected override async void OnStart()
    {
        await Shell.Current.GoToAsync("//DashboardView");

        base.OnStart();
    }
}
