using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Location
    {
        public int IdLocation { get; set; }
        public int IdClient { get; set; }
        public int IdVehicule { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal PrixTotal { get; set; }
        public string Statut { get; set; }
        public DateTime DateCreation { get; set; }
    }
}
