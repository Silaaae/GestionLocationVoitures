using GestionLocationVoitures.DAL.Models;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IClientRepository : IRepository<Client>
    {
        Client GetByEmail(string email);
        Client Authenticate(string email, string motDePasse);
        Client GetByNumeroPermis(string numeroPermis);
        List<Client> Search(string searchTerm);
        bool EmailExists(string email);
        bool NumeroPermisExists(string numeroPermis);
    }
}
