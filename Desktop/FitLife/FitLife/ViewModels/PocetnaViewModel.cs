using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using FitLife.Views;

namespace FitLife.ViewModels
{
    public class PocetnaViewModel : BindableObject
    {
        private string userName;
        private string weight;
        private string height;
        private string age;
        private bool isMale;
        private bool isFemale;
        private double bmi;

        public string UserName
        {
            get => userName;
            set
            {
                if (userName != value)
                {
                    userName = value;
                    OnPropertyChanged();
                }
            }
        }



        public string Weight
        {
            get => weight;
            set
            {
                if (weight != value)
                {
                    weight = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Height
        {
            get => height;
            set
            {
                if (height != value)
                {
                    height = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Age
        {
            get => age;
            set
            {
                if (age != value)
                {
                    age = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsMale
        {
            get => isMale;
            set
            {
                if (isMale != value)
                {
                    isMale = value;
                    isFemale = !value; 
                    OnPropertyChanged(nameof(IsMale));
                    OnPropertyChanged(nameof(IsFemale));
                }
            }
        }

        public bool IsFemale
        {
            get => isFemale;
            set
            {
                if (isFemale != value)
                {
                    isFemale = value;
                    isMale = !value; 
                    OnPropertyChanged(nameof(IsFemale));
                    OnPropertyChanged(nameof(IsMale));
                }
            }
        }

        public double BMI
        {
            get => bmi;
            private set
            {
                if (bmi != value)
                {
                    bmi = value;
                    OnPropertyChanged();
                }
            }
        }

       
        public ICommand CalculateBMICommand { get; }

        public PocetnaViewModel()
        {
            CalculateBMICommand = new Command(CalculateBMI);
            Weight = string.Empty;
            Height = string.Empty;
            Age = string.Empty;
        }

        private void CalculateBMI()
        {
            try
            {
                if (double.TryParse(Height, out double parsedHeight) && double.TryParse(Weight, out double parsedWeight))
                {
                    double heightInMeters = parsedHeight / 100;

                    BMI = parsedWeight / (heightInMeters * heightInMeters);

                    Application.Current.MainPage.Navigation.PushAsync(new RezultatiPage(BMI));
                }
                else
                {
                    Console.WriteLine("Invalid input for height or weight");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating BMI: {ex.Message}");
            }
        }
    }
}
