using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface ILocationRepository : IRepository<Location>
    {
        List<Location> GetByClient(int idClient);
        List<Location> GetByVehicule(int idVehicule);
        List<Location> GetByStatut(string statut);
        List<Location> GetByDateRange(DateTime dateDebut, DateTime dateFin);
        bool UpdateStatut(int idLocation, string nouveauStatut);
        decimal GetRevenusMois(int mois, int annee);
    }
}