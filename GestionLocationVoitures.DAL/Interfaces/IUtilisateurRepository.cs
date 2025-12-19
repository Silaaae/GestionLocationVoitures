using GestionLocationVoitures.DAL.Models;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IUtilisateurRepository : IRepository<Utilisateur>
    {
        Utilisateur Authenticate(string email, string motDePasse);
        Utilisateur GetByEmail(string email);
        bool EmailExists(string email);
        List<Utilisateur> GetByRole(string role);
    }
}