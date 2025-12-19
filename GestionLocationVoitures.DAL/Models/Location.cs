using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Location
    {
        public int IdLocation { get; set; }        // IdLocation
        public int IdClient { get; set; }          // FK Client
        public int IdVehicule { get; set; }        // FK Vehicule
        public DateTime DateDebut { get; set; }    // DateDebut
        public DateTime DateFin { get; set; }      // DateFin
        public decimal PrixTotal { get; set; }     // PrixTotal
        public string Statut { get; set; }         // Statut ('En cours', 'Terminée', 'Annulée')
        public DateTime DateCreation { get; set; } // DateCreation

        // ⚡ Navigation properties
        public Client Client { get; set; }         // Infos client
        public Vehicule Vehicule { get; set; }     // Infos véhicule

        // Propriétés pratiques pour TestConsole
        public string ClientComplet => $"{Client?.Nom} {Client?.Prenom}";
        public string VehiculeDescription => $"{Vehicule?.Marque} {Vehicule?.Modele}";
        public string VehiculeImmatriculation => Vehicule?.Matricule;
        public decimal MontantTotal => PrixTotal;
    }
}
