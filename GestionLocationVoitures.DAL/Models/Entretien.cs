using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Entretien
    {
        public int IdEntretien { get; set; }       // IdEntretien
        public int IdVehicule { get; set; }        // FK Vehicule
        public DateTime DateEntretien { get; set; } // DateEntretien
        public string TypeEntretien { get; set; }  // TypeEntretien (Vidange, Freins, Révision...)
        public string Description { get; set; }    // Description
        public decimal Cout { get; set; }          // Cout
        public int Kilometrage { get; set; }       // Kilometrage
        public string EffectuePar { get; set; }    // Effectué par
        public DateTime DateCreation { get; set; } // DateCreation

        // ⚡ Navigation property
        public Vehicule Vehicule { get; set; }     // Infos véhicule

        // Propriétés pratiques pour TestConsole
        public string VehiculeDescription => Vehicule != null ? $"{Vehicule.Marque} {Vehicule.Modele}" : "";
        public string VehiculeImmatriculation => Vehicule?.Matricule;
        public string Statut => DateEntretien < DateTime.Now ? "Terminé" : "À venir";
    }
}
