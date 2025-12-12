using System;
namespace GestionLocationVoitures.DAL.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }
        public int IdLocation { get; set; }
        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
        public string MethodePaiement { get; set; }
        public string Statut { get; set; }
        public string NumeroTransaction { get; set; }
        public string Observations { get; set; }
    }
}