using System.Collections.Generic;
using System.Linq;
using FitLife.Models;

namespace FitLife.ViewModels
{
    public class ReceptiViewModel : BazaViewModel
    {
        public List<Recept> FilteriraniRecepti { get; }

        public ReceptiViewModel(string filter)
        {
            var baza = new BazaViewModel();

            // Filtriranje na osnovu parametra "filter" (Manjak, Visak, Svi)
            FilteriraniRecepti = filter switch
            {
                "Manjak" => baza.Recepti.Where(r => r.Kalorije < 600).ToList(),
                "Visak" => baza.Recepti.Where(r => r.Kalorije > 600).ToList(),
                _ => baza.Recepti // "Svi"
            };
        }
    }
}
