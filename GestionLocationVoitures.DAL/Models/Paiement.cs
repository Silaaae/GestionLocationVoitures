using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }
        public int IdLocation { get; set; }
        public decimal Montant { get; set; }
        public string ModePaiement { get; set; } // Espèces, Carte bancaire, Virement
        public DateTime DatePaiement { get; set; }
        public string Statut { get; set; } // Payé, En attente, Annulé
    }
}
