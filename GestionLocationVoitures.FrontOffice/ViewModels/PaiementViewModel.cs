using System;

namespace GestionLocationVoitures.FrontOffice.ViewModels
{
    public class PaiementViewModel
    {
        public int IdPaiement { get; set; }
        public int IdLocation { get; set; }
        public decimal Montant { get; set; }
        public string ModePaiement { get; set; }
        public DateTime DatePaiement { get; set; }
        public string Statut { get; set; }
    }
}
