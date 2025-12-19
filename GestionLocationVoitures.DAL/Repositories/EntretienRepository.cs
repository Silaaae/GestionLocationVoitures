using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class EntretienRepository
    {
        public List<Entretien> GetAll()
        {
            var list = new List<Entretien>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT e.*, 
                             v.Marque, v.Modele, v.Matricule,
                             t.Libelle AS TypeVehicule
                      FROM Entretiens e
                      INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                      INNER JOIN TypeVehicules t ON v.IdTypeVehicule = t.IdTypeVehicule", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var entretien = new Entretien
                        {
                            IdEntretien = (int)reader["IdEntretien"],
                            IdVehicule = (int)reader["IdVehicule"],
                            DateEntretien = (DateTime)reader["DateEntretien"],
                            TypeEntretien = reader["TypeEntretien"].ToString(),
                            Description = reader["Description"].ToString(),
                            Cout = reader["Cout"] != DBNull.Value ? (decimal)reader["Cout"] : 0,
                            Kilometrage = reader["Kilometrage"] != DBNull.Value ? (int)reader["Kilometrage"] : 0,
                            EffectuePar = reader["EffectuePar"].ToString(),
                            DateCreation = (DateTime)reader["DateCreation"],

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
                        };

                        list.Add(entretien);
                    }
                }
            }

            return list;
        }

        public List<Entretien> GetEntretiensAVenir(int jours)
        {
            var all = GetAll();
            var dateLimite = DateTime.Now.AddDays(jours);
            return all.FindAll(e => e.DateEntretien >= DateTime.Now && e.DateEntretien <= dateLimite);
        }

        public List<Entretien> GetByStatut(string statut)
        {
            var all = GetAll();
            if (statut.Equals("Terminé", StringComparison.OrdinalIgnoreCase))
                return all.FindAll(e => e.DateEntretien < DateTime.Now);
            else if (statut.Equals("À venir", StringComparison.OrdinalIgnoreCase))
                return all.FindAll(e => e.DateEntretien >= DateTime.Now);
            else
                return new List<Entretien>();
        }
    }
}
