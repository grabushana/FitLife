using Microsoft.Maui.Controls;
using FitLife.ViewModels;

namespace FitLife.Views
{
    public partial class RezultatiPage : ContentPage
    {
        public RezultatiPage(double bmi)
        {
            InitializeComponent();
            BindingContext = new RezultatiViewModel
            {
                BMI = bmi // Pass BMI value to ViewModel
            };


        }
    }
}
