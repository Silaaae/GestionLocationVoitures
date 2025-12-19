using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface ITypeVehiculeRepository : IRepository<TypeVehicule>
    {
        TypeVehicule GetByNom(string nom);
    }
}