namespace GestionLocationVoitures.FrontOffice.ViewModels
{
    public class VehiculeViewModel
    {
        public int IdVehicule { get; set; }
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public string Couleur { get; set; }
        public int Kilometrage { get; set; }
        public decimal PrixJour { get; set; }
        public string TypeVehicule { get; set; } // Libelle du type
        public bool Disponible { get; set; }
    }
}
