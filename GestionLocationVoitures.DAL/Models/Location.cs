using System;
namespace GestionLocationVoitures.DAL.Models
{
    public class Location
    {
        public int IdLocation { get; set; }
        public int IdClient { get; set; }
        public int IdVehicule { get; set; }
        public int? IdEmploye { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public DateTime? DateRetourEffectif { get; set; }
        public string LieuDepart { get; set; }
        public string LieuRetour { get; set; }
        public int KilometrageDepart { get; set; }
        public int? KilometrageRetour { get; set; }
        public decimal MontantJours { get; set; }
        public decimal MontantCaution { get; set; }
        public decimal MontantTotal { get; set; }
        public decimal MontantPaye { get; set; }
        public string Statut { get; set; }
        public string QRCode { get; set; }
        public string Observations { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string EmailClient { get; set; }
        public string VehiculeDescription { get; set; }
        public string VehiculeImmatriculation { get; set; }
        public string ClientComplet => $"{PrenomClient} {NomClient}";
        public int NombreJours => (DateFin - DateDebut).Days;
        public decimal MontantRestant => MontantTotal - MontantPaye;
    }
}