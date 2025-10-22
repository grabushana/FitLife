using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;

public partial class LoginViewModel : ObservableObject
{
    private readonly FirebaseAuthClient _firebaseAuthClient;

    public static string UserEmail { get; private set; }

    public LoginViewModel(FirebaseAuthClient firebaseAuthClient)
    {
        _firebaseAuthClient = firebaseAuthClient;
    }

    [ObservableProperty]
    private string _email;

    [ObservableProperty]
    private string _password;

    [RelayCommand]
    private async Task Login()
    {
        try
        {
            var userCredential = await _firebaseAuthClient.SignInWithEmailAndPasswordAsync(Email, Password);
            UserEmail = Email;  // Spremi email u statičku promenljivu
            await Application.Current.MainPage.DisplayAlert("Uspješno", "Prijavili ste se", "OK");
            Email = string.Empty;
            Password = string.Empty;
            await Shell.Current.GoToAsync("//Pocetna");
        }
        catch (Exception e)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"{e}", "OK");
        }
    }
}
