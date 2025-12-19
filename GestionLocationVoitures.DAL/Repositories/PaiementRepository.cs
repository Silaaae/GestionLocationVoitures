using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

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
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Paiements";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Paiement
                        {
                            IdPaiement = (int)reader["IdPaiement"],
                            IdLocation = (int)reader["IdLocation"],
                            Montant = (decimal)reader["Montant"],
                            ModePaiement = reader["ModePaiement"].ToString(),
                            DatePaiement = (DateTime)reader["DatePaiement"],
                            Statut = reader["Statut"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Paiement GetById(int id)
        {
            return GetAll().FirstOrDefault(p => p.IdPaiement == id);
        }

        public void Add(Paiement paiement)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Paiements (IdLocation, Montant, ModePaiement, Statut)
                    VALUES (@IdLocation, @Montant, @ModePaiement, @Statut)";
                cmd.Parameters.AddWithValue("@IdLocation", paiement.IdLocation);
                cmd.Parameters.AddWithValue("@Montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@ModePaiement", paiement.ModePaiement);
                cmd.Parameters.AddWithValue("@Statut", paiement.Statut);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Paiement paiement)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    UPDATE Paiements
                    SET IdLocation=@IdLocation,
                        Montant=@Montant,
                        ModePaiement=@ModePaiement,
                        Statut=@Statut
                    WHERE IdPaiement=@Id";
                cmd.Parameters.AddWithValue("@Id", paiement.IdPaiement);
                cmd.Parameters.AddWithValue("@IdLocation", paiement.IdLocation);
                cmd.Parameters.AddWithValue("@Montant", paiement.Montant);
                cmd.Parameters.AddWithValue("@ModePaiement", paiement.ModePaiement);
                cmd.Parameters.AddWithValue("@Statut", paiement.Statut);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Paiements WHERE IdPaiement=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
