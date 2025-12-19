using System;

namespace GestionLocationVoitures.FrontOffice.ViewModels
{
    public class EntretienViewModel
    {
        public int IdEntretien { get; set; }
        public string VehiculeDescription { get; set; }
        public DateTime DateEntretien { get; set; }
        public string TypeEntretien { get; set; }
        public string Description { get; set; }
        public decimal Cout { get; set; }
        public int Kilometrage { get; set; }
        public string EffectuePar { get; set; }
    }
}
