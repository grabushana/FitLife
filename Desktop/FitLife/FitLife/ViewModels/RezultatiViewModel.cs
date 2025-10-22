using System.Windows.Input;
using Microsoft.Maui.Controls;
using FitLife.Views;

namespace FitLife.ViewModels
{
    public class RezultatiViewModel : BindableObject
    {
        private double bmi;
        private string bmiRecommendation;

        // BMI property
        public double BMI
        {
            get => bmi;
            set
            {
                if (bmi != value)
                {
                    bmi = value;
                    OnPropertyChanged();
                    UpdateRecommendation();
                }
            }
        }

        // BMI Recommendation
        public string BMIRecommendation
        {
            get => bmiRecommendation;
            private set
            {
                if (bmiRecommendation != value)
                {
                    bmiRecommendation = value;
                    OnPropertyChanged();
                }
            }
        }

        // Commands
        public ICommand NavigateToReceptiCommand { get; }

        public RezultatiViewModel()
        {
            NavigateToReceptiCommand = new Command<string>(NavigateToRecepti);
        }

        private async void NavigateToRecepti(string filter)
        {
            await Application.Current.MainPage.Navigation.PushAsync(new ReceptiPage(filter));
        }

        private void UpdateRecommendation()
        {
            if (BMI < 18.5)
            {
                BMIRecommendation = "Trebate se udebljati";
            }
            else if (BMI >= 18.5 && BMI <= 24.9)
            {
                BMIRecommendation = "Savršen rezultat! Čestitamo!";
            }
            else
            {
                BMIRecommendation = "Trebate smršati";
            }
        }

        private void ShowRecipes(string type)
        {
            string message = type switch
            {
                "WeightLoss" => "Prikazujemo recepte za mršavljenje.",
                "All" => "Prikazujemo sve recepte.",
                "WeightGain" => "Prikazujemo recepte za debljanje.",
                _ => "Nepoznata opcija."
            };

            Application.Current.MainPage.DisplayAlert("Recepti", message, "OK");
        }
    }
}
