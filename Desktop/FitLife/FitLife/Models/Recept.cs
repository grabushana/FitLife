namespace FitLife.Models
{
    public class Recept
    {
        public string Ime { get; set; }
        public string Slika { get; set; } 
        public int Kalorije { get; set; } 
        public string Opis { get; set; } 
        public string[] OsnovniSastojci { get; set; } 

        public Recept(string ime, string slika, int kalorije, string opis, string[] osnovniSastojci)
        {
            Ime = ime;
            Slika = slika;
            Kalorije = kalorije;
            Opis = opis;
            OsnovniSastojci = osnovniSastojci;
        }
    }
}
