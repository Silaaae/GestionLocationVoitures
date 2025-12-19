using System;

namespace GestionLocationVoitures.FrontOffice.ViewModels
{
    public class LocationViewModel
    {
        public int IdLocation { get; set; }
        public string ClientNom { get; set; }
        public string ClientEmail { get; set; }
        public string VehiculeDescription { get; set; }
        public string VehiculeMatricule { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal PrixTotal { get; set; }
        public string Statut { get; set; }
    }
}
