using System;
namespace GestionLocationVoitures.DAL.Models
{
    public class Vehicule
    {
        public int IdVehicule { get; set; }
        public int IdTypeVehicule { get; set; }
        public string Immatriculation { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public string Couleur { get; set; }
        public int Kilometrage { get; set; }
        public string NumeroChassis { get; set; }
        public string Carburant { get; set; }
        public string Transmission { get; set; }
        public bool Climatisation { get; set; }
        public bool GPS { get; set; }
        public string Statut { get; set; }
        public string ImageURL { get; set; }
        public DateTime? DateAchat { get; set; }
        public DateTime? DateMiseEnService { get; set; }
        public decimal? PrixAchat { get; set; }
        public DateTime DateCreation { get; set; }
        public string TypeVehiculeNom { get; set; }
        public decimal TarifJournalier { get; set; }
        public string Description => $"{Marque} {Modele} ({Annee})";
    }
}