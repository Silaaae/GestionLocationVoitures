using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL;
namespace GestionLocationVoitures.DAL.Repositories
{
    public class PaiementRepository : IPaiementRepository
    {
        public List<Paiement> GetAll()
        {
            List<Paiement> paiements = new List<Paiement>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Paiements ORDER BY DatePaiement DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    paiements.Add(MapToPaiement(reader));
                }
            }
            return paiements;
        }

        public Paiement GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Paiements WHERE IdPaiement = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToPaiement(reader);
                }
            }
            return null;
        }

        public bool Add(Paiement entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Paiements (IdLocation, Montant, MethodePaiement, 
                                Statut, NumeroTransaction, Observations)
                                VALUES (@IdLocation, @Montant, @MethodePaiement, @Statut, 
                                @NumeroTransaction, @Observations);
                                UPDATE Locations SET MontantPaye = MontantPaye + @Montant 
                                WHERE IdLocation = @IdLocation";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Paiement entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Paiements SET IdLocation=@IdLocation, Montant=@Montant, 
                                DatePaiement=@DatePaiement, MethodePaiement=@MethodePaiement, 
                                Statut=@Statut, NumeroTransaction=@NumeroTransaction, 
                                Observations=@Observations WHERE IdPaiement=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdPaiement);
                cmd.Parameters.AddWithValue("@DatePaiement", entity.DatePaiement);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Paiements SET Statut = 'Annule' WHERE IdPaiement = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Paiement> GetByLocation(int idLocation)
        {
            List<Paiement> paiements = new List<Paiement>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Paiements WHERE IdLocation = @IdLocation ORDER BY DatePaiement DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLocation", idLocation);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    paiements.Add(MapToPaiement(reader));
                }
            }
            return paiements;
        }

        public decimal GetTotalPaiementsLocation(int idLocation)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT ISNULL(SUM(Montant), 0) FROM Paiements 
                                WHERE IdLocation = @IdLocation AND Statut = 'Valide'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLocation", idLocation);
                conn.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Paiements WHERE Statut = 'Valide'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private Paiement MapToPaiement(SqlDataReader reader)
        {
            return new Paiement
            {
                IdPaiement = (int)reader["IdPaiement"],
                IdLocation = (int)reader["IdLocation"],
                Montant = (decimal)reader["Montant"],
                DatePaiement = (DateTime)reader["DatePaiement"],
                MethodePaiement = reader["MethodePaiement"].ToString(),
                Statut = reader["Statut"].ToString(),
                NumeroTransaction = reader["NumeroTransaction"]?.ToString(),
                Observations = reader["Observations"]?.ToString()
            };
        }

        private void AddParameters(SqlCommand cmd, Paiement paiement)
        {
            cmd.Parameters.AddWithValue("@IdLocation", paiement.IdLocation);
            cmd.Parameters.AddWithValue("@Montant", paiement.Montant);
            cmd.Parameters.AddWithValue("@MethodePaiement", paiement.MethodePaiement);
            cmd.Parameters.AddWithValue("@Statut", paiement.Statut);
            cmd.Parameters.AddWithValue("@NumeroTransaction", (object)paiement.NumeroTransaction ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observations", (object)paiement.Observations ?? DBNull.Value);
        }
    }
}
