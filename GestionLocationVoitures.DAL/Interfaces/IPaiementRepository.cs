using GestionLocationVoitures.DAL.Models;
using System.Collections.Generic;

namespace GestionLocationVoitures.DAL.Repositories
{
    public interface IPaiementRepository
    {
        List<Paiement> GetAll();
        Paiement GetById(int id);
        bool Add(Paiement paiement);
        bool Update(Paiement paiement);
        bool Delete(int id);
    }
}
