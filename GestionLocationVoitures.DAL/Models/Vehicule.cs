using System;

namespace GestionLocationVoitures.DAL.Models
{
    public class Vehicule
    {
        public int IdVehicule { get; set; }
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public string Couleur { get; set; }
        public int Kilometrage { get; set; }
        public decimal PrixJour { get; set; }
        public int IdTypeVehicule { get; set; }
        public bool Disponible { get; set; }
        public DateTime DateCreation { get; set; }
    }
}
