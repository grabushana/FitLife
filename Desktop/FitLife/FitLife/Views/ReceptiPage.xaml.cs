using Microsoft.Maui.Controls;
using FitLife.ViewModels;
using FitLife.Views;

namespace FitLife.Views
{
    public partial class ReceptiPage : ContentPage
    {
        public ReceptiPage(string filter)
        {
            InitializeComponent();
            BindingContext = new ReceptiViewModel(filter); // Prosljeđivanje filtera u ViewModel
        }

        async void Button_Back(object sender, EventArgs e)
        {
            await Navigation.PopAsync();  // Ovdje se navigira unazad
        }

    }
}
