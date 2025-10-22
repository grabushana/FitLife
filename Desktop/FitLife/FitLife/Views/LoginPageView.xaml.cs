using FitLife.ViewModels;
using FitLife.Models;

namespace FitLife.Views;

public partial class LoginPageView : ContentPage
{
    public LoginPageView(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void Button_Clicked_Back(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//DashboardView");

    }
    private async void SignUp_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//RegisterPage");
    }

}