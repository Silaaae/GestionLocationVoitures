using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }      // IdPaiement
        public int IdLocation { get; set; }      // FK vers Location
        public decimal Montant { get; set; }     // Montant
        public string ModePaiement { get; set; } // ModePaiement ('Espèces', 'Carte bancaire', 'Virement')
        public DateTime DatePaiement { get; set; } // DatePaiement
        public string Statut { get; set; }       // Statut ('Payé', 'En attente', 'Annulé')

        // ⚡ Navigation property
        public Location Location { get; set; }   // Infos de la location associée

        // Propriétés pratiques pour TestConsole
        public decimal MontantTotal => Montant;
        public string ClientComplet => Location?.ClientComplet;
        public string VehiculeDescription => Location?.VehiculeDescription;
    }
}
