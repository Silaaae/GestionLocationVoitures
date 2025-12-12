using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IVehiculeRepository : IRepository<Vehicule>
    {
        List<Vehicule> GetByStatut(string statut);
        List<Vehicule> GetDisponibles(DateTime dateDebut, DateTime dateFin);
        List<Vehicule> GetByTypeVehicule(int idTypeVehicule);
        Vehicule GetByImmatriculation(string immatriculation);
        bool UpdateStatut(int idVehicule, string nouveauStatut);
    }
}