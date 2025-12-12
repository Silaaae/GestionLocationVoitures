using GestionLocationVoitures.DAL.Models;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IPaiementRepository : IRepository<Paiement>
    {
        List<Paiement> GetByLocation(int idLocation);
        decimal GetTotalPaiementsLocation(int idLocation);
    }
}