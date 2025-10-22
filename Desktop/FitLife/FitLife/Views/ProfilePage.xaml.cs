namespace FitLife.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();

            // Uzimanje korisničkog imena iz emaila
            var privremeni = LoginViewModel.UserEmail?.Split('@')[0];
            if (!string.IsNullOrEmpty(privremeni))
            {
               
                var ime = privremeni.Substring(0, 1).ToUpper() + privremeni.Substring(1).ToLower();
                Ime.Text = ime;
            }

            // Dodavanje lokacije
            //Lokacija.Text = "Zenica, Bosna i Hercegovina";

            Email.Text = LoginViewModel.UserEmail ?? "fake@gmail.com";
        }
    }
}
