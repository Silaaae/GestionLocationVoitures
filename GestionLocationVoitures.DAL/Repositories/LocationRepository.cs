using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class LocationRepository
    {
        public List<Location> GetAll()
        {
            var list = new List<Location>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT l.*, 
                             c.Nom AS ClientNom, c.Prenom AS ClientPrenom, c.Email AS ClientEmail,
                             v.Marque, v.Modele, v.Matricule, v.Disponible,
                             t.Libelle AS TypeVehicule
                      FROM Locations l
                      INNER JOIN Clients c ON l.IdClient = c.IdClient
                      INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                      INNER JOIN TypeVehicules t ON v.IdTypeVehicule = t.IdTypeVehicule", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var location = new Location
                        {
                            IdLocation = (int)reader["IdLocation"],
                            IdClient = (int)reader["IdClient"],
                            IdVehicule = (int)reader["IdVehicule"],
                            DateDebut = (DateTime)reader["DateDebut"],
                            DateFin = (DateTime)reader["DateFin"],
                            PrixTotal = (decimal)reader["PrixTotal"],
                            Statut = reader["Statut"].ToString(),
                            DateCreation = (DateTime)reader["DateCreation"],

                            Client = new Client
                            {
                                IdClient = (int)reader["IdClient"],
                                Nom = reader["ClientNom"].ToString(),
                                Prenom = reader["ClientPrenom"].ToString(),
                                Email = reader["ClientEmail"].ToString()
                            },

                            Vehicule = new Vehicule
                            {
                                IdVehicule = (int)reader["IdVehicule"],
                                Marque = reader["Marque"].ToString(),
                                Modele = reader["Modele"].ToString(),
                                Matricule = reader["Matricule"].ToString(),
                                Disponible = (bool)reader["Disponible"],
                                TypeVehicule = new TypeVehicule
                                {
                                    Libelle = reader["TypeVehicule"].ToString()
                                }
                            }
                        };

                        list.Add(location);
                    }
                }
            }

            return list;
        }

        // Méthodes supplémentaires
        public List<Location> GetByStatut(string statut)
        {
            var all = GetAll();
            return all.FindAll(l => l.Statut.Equals(statut, StringComparison.OrdinalIgnoreCase));
        }

        public decimal GetRevenusMois(int mois, int annee)
        {
            var all = GetAll();
            decimal total = 0;
            foreach (var l in all)
            {
                if (l.DateDebut.Month == mois && l.DateDebut.Year == annee)
                {
                    total += l.PrixTotal;
                }
            }
            return total;
        }
    }
}
