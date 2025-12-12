using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL;
namespace GestionLocationVoitures.DAL.Repositories
{
    public class EntretienRepository : IEntretienRepository
    {
        public List<Entretien> GetAll()
        {
            List<Entretien> entretiens = new List<Entretien>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT e.*, v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Entretiens e
                                INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                                ORDER BY e.DateEntretien DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    entretiens.Add(MapToEntretien(reader));
                }
            }
            return entretiens;
        }

        public Entretien GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT e.*, v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Entretiens e
                                INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                                WHERE e.IdEntretien = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToEntretien(reader);
                }
            }
            return null;
        }

        public bool Add(Entretien entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Entretiens (IdVehicule, TypeEntretien, DateEntretien, 
                                DateProchainEntretien, KilometrageEntretien, Description, Cout, 
                                Garage, Statut)
                                VALUES (@IdVehicule, @TypeEntretien, @DateEntretien, 
                                @DateProchainEntretien, @KilometrageEntretien, @Description, 
                                @Cout, @Garage, @Statut)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Entretien entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Entretiens SET IdVehicule=@IdVehicule, 
                                TypeEntretien=@TypeEntretien, DateEntretien=@DateEntretien, 
                                DateProchainEntretien=@DateProchainEntretien, 
                                KilometrageEntretien=@KilometrageEntretien, Description=@Description, 
                                Cout=@Cout, Garage=@Garage, Statut=@Statut
                                WHERE IdEntretien=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdEntretien);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Entretiens SET Statut = 'Annule' WHERE IdEntretien = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Entretien> GetByVehicule(int idVehicule)
        {
            List<Entretien> entretiens = new List<Entretien>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT e.*, v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Entretiens e
                                INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                                WHERE e.IdVehicule = @IdVehicule
                                ORDER BY e.DateEntretien DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdVehicule", idVehicule);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    entretiens.Add(MapToEntretien(reader));
                }
            }
            return entretiens;
        }

        public List<Entretien> GetEntretiensAVenir(int nombreJours)
        {
            List<Entretien> entretiens = new List<Entretien>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT e.*, v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Entretiens e
                                INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                                WHERE e.DateProchainEntretien IS NOT NULL
                                AND e.DateProchainEntretien BETWEEN GETDATE() AND DATEADD(DAY, @NombreJours, GETDATE())
                                AND e.Statut = 'Planifie'
                                ORDER BY e.DateProchainEntretien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreJours", nombreJours);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    entretiens.Add(MapToEntretien(reader));
                }
            }
            return entretiens;
        }

        public List<Entretien> GetByStatut(string statut)
        {
            List<Entretien> entretiens = new List<Entretien>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT e.*, v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Entretiens e
                                INNER JOIN Vehicules v ON e.IdVehicule = v.IdVehicule
                                WHERE e.Statut = @Statut
                                ORDER BY e.DateEntretien DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", statut);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    entretiens.Add(MapToEntretien(reader));
                }
            }
            return entretiens;
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Entretiens WHERE Statut != 'Annule'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private Entretien MapToEntretien(SqlDataReader reader)
        {
            return new Entretien
            {
                IdEntretien = (int)reader["IdEntretien"],
                IdVehicule = (int)reader["IdVehicule"],
                TypeEntretien = reader["TypeEntretien"].ToString(),
                DateEntretien = (DateTime)reader["DateEntretien"],
                DateProchainEntretien = reader["DateProchainEntretien"] as DateTime?,
                KilometrageEntretien = (int)reader["KilometrageEntretien"],
                Description = reader["Description"]?.ToString(),
                Cout = (decimal)reader["Cout"],
                Garage = reader["Garage"]?.ToString(),
                Statut = reader["Statut"].ToString(),
                DateCreation = (DateTime)reader["DateCreation"],
                VehiculeImmatriculation = reader["VehiculeImmatriculation"].ToString(),
                VehiculeDescription = reader["VehiculeDescription"].ToString()
            };
        }

        private void AddParameters(SqlCommand cmd, Entretien entretien)
        {
            cmd.Parameters.AddWithValue("@IdVehicule", entretien.IdVehicule);
            cmd.Parameters.AddWithValue("@TypeEntretien", entretien.TypeEntretien);
            cmd.Parameters.AddWithValue("@DateEntretien", entretien.DateEntretien);
            cmd.Parameters.AddWithValue("@DateProchainEntretien", (object)entretien.DateProchainEntretien ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@KilometrageEntretien", entretien.KilometrageEntretien);
            cmd.Parameters.AddWithValue("@Description", (object)entretien.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cout", entretien.Cout);
            cmd.Parameters.AddWithValue("@Garage", (object)entretien.Garage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Statut", entretien.Statut);
        }
    }
}