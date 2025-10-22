namespace FitLife.Views;
using FitLife.ViewModels;

    public partial class Pocetna : ContentPage
    {
        public Pocetna()
        {
            InitializeComponent();
            BindingContext = new PocetnaViewModel(); // Set ViewModel as binding context
        }


    }
