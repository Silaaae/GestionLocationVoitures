using System;
namespace GestionLocationVoitures.DAL.Models
{
    public class TypeVehicule
    {
        public int IdTypeVehicule { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal TarifJournalier { get; set; }
        public decimal? TarifHebdomadaire { get; set; }
        public decimal? TarifMensuel { get; set; }
        public decimal Caution { get; set; }
        public int NombrePassagers { get; set; }
        public DateTime DateCreation { get; set; }
    }
}