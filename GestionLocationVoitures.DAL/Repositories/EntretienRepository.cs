using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class EntretienRepository
    {
        // ==========================
        // GET ALL ENTRETIENS
        // ==========================
        public List<Entretien> GetAll()
        {
            var list = new List<Entretien>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                var cmd = new SqlCommand(
                    @"SELECT e.*,
                             v.Marque,
                             v.Modele,
                             v.Matricule
                      FROM Entretiens e
                      INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule",
                    conn);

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
                                Matricule = reader["Matricule"].ToString()
                            }
                        };

                        list.Add(entretien);
                    }
                }
            }

            return list;
        }

        // ==========================
        // GET ENTRETIENS À VENIR
        // ==========================
        public List<Entretien> GetEntretiensAVenir(int jours)
        {
            var dateLimite = DateTime.Now.AddDays(jours);
            var result = new List<Entretien>();

            foreach (var e in GetAll())
            {
                if (e.DateEntretien >= DateTime.Now && e.DateEntretien <= dateLimite)
                {
                    result.Add(e);
                }
            }

            return result;
        }

        // ==========================
        // GET ENTRETIENS PAR STATUT
        // ==========================
        public List<Entretien> GetByStatut(string statut)
        {
            var result = new List<Entretien>();
            var now = DateTime.Now;

            foreach (var e in GetAll())
            {
                if (statut.Equals("Terminé", StringComparison.OrdinalIgnoreCase)
                    && e.DateEntretien < now)
                {
                    result.Add(e);
                }
                else if (statut.Equals("À venir", StringComparison.OrdinalIgnoreCase)
                         && e.DateEntretien >= now)
                {
                    result.Add(e);
                }
            }

            return result;
        }
    }
}
