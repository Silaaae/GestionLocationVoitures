using System;
namespace GestionLocationVoitures.DAL.Models
{
    public class Entretien
    {
        public int IdEntretien { get; set; }
        public int IdVehicule { get; set; }
        public string TypeEntretien { get; set; }
        public DateTime DateEntretien { get; set; }
        public DateTime? DateProchainEntretien { get; set; }
        public int KilometrageEntretien { get; set; }
        public string Description { get; set; }
        public decimal Cout { get; set; }
        public string Garage { get; set; }
        public string Statut { get; set; }
        public DateTime DateCreation { get; set; }
        public string VehiculeImmatriculation { get; set; }
        public string VehiculeDescription { get; set; }
    }
}
