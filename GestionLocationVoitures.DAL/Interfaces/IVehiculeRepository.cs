using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;

namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IVehiculeRepository : IRepository<Vehicule>
    {
        Vehicule GetByImmatriculation(string immatriculation);
        List<Vehicule> GetByStatut(string statut); // "Disponible", "Loue", etc.
        //List<Vehicule> GetByType(int idTypeVehicule);
        List<Vehicule> Search(string searchTerm); // recherche sur Marque, Modele ou Immatriculation
        bool ImmatriculationExists(string immatriculation);
        bool NumeroChassisExists(string numeroChassis);
    }
}
