namespace GestionLocationVoitures.DAL.Models
{
    public class TypeVehicule
    {
        public int IdTypeVehicule { get; set; }

        // 🔁 correspond à la colonne Libelle
        public string Libelle { get; set; }

        public string Description { get; set; }

        public bool Actif { get; set; }
    }
}
