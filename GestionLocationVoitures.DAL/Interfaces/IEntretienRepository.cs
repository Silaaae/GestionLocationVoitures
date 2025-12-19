using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
namespace GestionLocationVoitures.DAL.Interfaces
{
    public interface IEntretienRepository : IRepository<Entretien>
    {
        List<Entretien> GetByVehicule(int idVehicule);
        List<Entretien> GetEntretiensAVenir(int nombreJours);
        List<Entretien> GetByStatut(string statut);
    }
}
