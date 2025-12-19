using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class PaiementRepository
    {
        public List<Paiement> GetAll()
        {
            var list = new List<Paiement>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT p.*, 
                             l.IdClient, l.IdVehicule, l.DateDebut, l.DateFin, l.PrixTotal, l.Statut AS StatutLocation,
                             c.Nom AS ClientNom, c.Prenom AS ClientPrenom,
                             v.Marque, v.Modele, v.Matricule,
                             t.Libelle AS TypeVehicule
                      FROM Paiements p
                      INNER JOIN Locations l ON p.IdLocation = l.IdLocation
                      INNER JOIN Clients c ON l.IdClient = c.IdClient
                      INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                      INNER JOIN TypeVehicules t ON v.IdTypeVehicule = t.IdTypeVehicule", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var paiement = new Paiement
                        {
                            IdPaiement = (int)reader["IdPaiement"],
                            IdLocation = (int)reader["IdLocation"],
                            Montant = (decimal)reader["Montant"],
                            ModePaiement = reader["ModePaiement"].ToString(),
                            DatePaiement = (DateTime)reader["DatePaiement"],
                            Statut = reader["Statut"].ToString(),

                            Location = new Location
                            {
                                IdLocation = (int)reader["IdLocation"],
                                IdClient = (int)reader["IdClient"],
                                IdVehicule = (int)reader["IdVehicule"],
                                DateDebut = (DateTime)reader["DateDebut"],
                                DateFin = (DateTime)reader["DateFin"],
                                PrixTotal = (decimal)reader["PrixTotal"],
                                Statut = reader["StatutLocation"].ToString(),

                                Client = new Client
                                {
                                    IdClient = (int)reader["IdClient"],
                                    Nom = reader["ClientNom"].ToString(),
                                    Prenom = reader["ClientPrenom"].ToString()
                                },

                                Vehicule = new Vehicule
                                {
                                    IdVehicule = (int)reader["IdVehicule"],
                                    Marque = reader["Marque"].ToString(),
                                    Modele = reader["Modele"].ToString(),
                                    Matricule = reader["Matricule"].ToString(),
                                    TypeVehicule = new TypeVehicule
                                    {
                                        Libelle = reader["TypeVehicule"].ToString()
                                    }
                                }
                            }
                        };

                        list.Add(paiement);
                    }
                }
            }

            return list;
        }

        public List<Paiement> GetByStatut(string statut)
        {
            var all = GetAll();
            return all.FindAll(p => p.Statut.Equals(statut, StringComparison.OrdinalIgnoreCase));
        }
    }
}
