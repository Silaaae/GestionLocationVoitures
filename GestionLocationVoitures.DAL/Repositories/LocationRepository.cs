using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        public List<Location> GetAll()
        {
            List<Location> locations = new List<Location>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient, 
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                ORDER BY l.DateCreation DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(MapToLocation(reader));
                }
            }
            return locations;
        }

        public Location GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient,
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                WHERE l.IdLocation = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToLocation(reader);
                }
            }
            return null;
        }

        public bool Add(Location entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Locations (IdClient, IdVehicule, IdEmploye, DateDebut, 
                                DateFin, LieuDepart, LieuRetour, KilometrageDepart, MontantJours, 
                                MontantCaution, MontantTotal, MontantPaye, Statut, QRCode, Observations)
                                VALUES (@IdClient, @IdVehicule, @IdEmploye, @DateDebut, @DateFin, 
                                @LieuDepart, @LieuRetour, @KilometrageDepart, @MontantJours, 
                                @MontantCaution, @MontantTotal, @MontantPaye, @Statut, @QRCode, @Observations)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Location entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Locations SET IdClient=@IdClient, IdVehicule=@IdVehicule, 
                                IdEmploye=@IdEmploye, DateDebut=@DateDebut, DateFin=@DateFin, 
                                DateRetourEffectif=@DateRetourEffectif, LieuDepart=@LieuDepart, 
                                LieuRetour=@LieuRetour, KilometrageDepart=@KilometrageDepart, 
                                KilometrageRetour=@KilometrageRetour, MontantJours=@MontantJours, 
                                MontantCaution=@MontantCaution, MontantTotal=@MontantTotal, 
                                MontantPaye=@MontantPaye, Statut=@Statut, QRCode=@QRCode, 
                                Observations=@Observations, DateModification=GETDATE()
                                WHERE IdLocation=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdLocation);
                cmd.Parameters.AddWithValue("@DateRetourEffectif", (object)entity.DateRetourEffectif ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@KilometrageRetour", (object)entity.KilometrageRetour ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Locations SET Statut = 'Annulee' WHERE IdLocation = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Location> GetByClient(int idClient)
        {
            List<Location> locations = new List<Location>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient,
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                WHERE l.IdClient = @IdClient
                                ORDER BY l.DateCreation DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdClient", idClient);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(MapToLocation(reader));
                }
            }
            return locations;
        }

        public List<Location> GetByVehicule(int idVehicule)
        {
            List<Location> locations = new List<Location>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient,
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                WHERE l.IdVehicule = @IdVehicule
                                ORDER BY l.DateCreation DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdVehicule", idVehicule);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(MapToLocation(reader));
                }
            }
            return locations;
        }

        public List<Location> GetByStatut(string statut)
        {
            List<Location> locations = new List<Location>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient,
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                WHERE l.Statut = @Statut
                                ORDER BY l.DateCreation DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", statut);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(MapToLocation(reader));
                }
            }
            return locations;
        }

        public List<Location> GetByDateRange(DateTime dateDebut, DateTime dateFin)
        {
            List<Location> locations = new List<Location>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT l.*, c.Nom AS NomClient, c.Prenom AS PrenomClient, 
                                c.Email AS EmailClient,
                                v.Immatriculation AS VehiculeImmatriculation,
                                v.Marque + ' ' + v.Modele AS VehiculeDescription
                                FROM Locations l
                                INNER JOIN Clients c ON l.IdClient = c.IdClient
                                INNER JOIN Vehicules v ON l.IdVehicule = v.IdVehicule
                                WHERE l.DateDebut >= @DateDebut AND l.DateFin <= @DateFin
                                ORDER BY l.DateCreation DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DateDebut", dateDebut);
                cmd.Parameters.AddWithValue("@DateFin", dateFin);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    locations.Add(MapToLocation(reader));
                }
            }
            return locations;
        }

        public bool UpdateStatut(int idLocation, string nouveauStatut)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Locations SET Statut = @Statut, DateModification = GETDATE() WHERE IdLocation = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", nouveauStatut);
                cmd.Parameters.AddWithValue("@Id", idLocation);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public decimal GetRevenusMois(int mois, int annee)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT ISNULL(SUM(MontantPaye), 0) FROM Locations 
                                WHERE MONTH(DateCreation) = @Mois AND YEAR(DateCreation) = @Annee
                                AND Statut = 'Terminee'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Mois", mois);
                cmd.Parameters.AddWithValue("@Annee", annee);
conn.Open();
return (decimal)cmd.ExecuteScalar();
            }
        }

        public int CountActifs()
{
    using (SqlConnection conn = DatabaseHelper.GetConnection())
    {
        string query = "SELECT COUNT(*) FROM Locations WHERE Statut != 'Annulee'";
        SqlCommand cmd = new SqlCommand(query, conn);
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }
}

private Location MapToLocation(SqlDataReader reader)
{
    return new Location
    {
        IdLocation = (int)reader["IdLocation"],
        IdClient = (int)reader["IdClient"],
        IdVehicule = (int)reader["IdVehicule"],
        IdEmploye = reader["IdEmploye"] as int?,
        DateDebut = (DateTime)reader["DateDebut"],
        DateFin = (DateTime)reader["DateFin"],
        DateRetourEffectif = reader["DateRetourEffectif"] as DateTime?,
        LieuDepart = reader["LieuDepart"].ToString(),
        LieuRetour = reader["LieuRetour"].ToString(),
        KilometrageDepart = (int)reader["KilometrageDepart"],
        KilometrageRetour = reader["KilometrageRetour"] as int?,
        MontantJours = (decimal)reader["MontantJours"],
        MontantCaution = (decimal)reader["MontantCaution"],
        MontantTotal = (decimal)reader["MontantTotal"],
        MontantPaye = (decimal)reader["MontantPaye"],
        Statut = reader["Statut"].ToString(),
        QRCode = reader["QRCode"]?.ToString(),
        Observations = reader["Observations"]?.ToString(),
        DateCreation = (DateTime)reader["DateCreation"],
        DateModification = reader["DateModification"] as DateTime?,
        NomClient = reader["NomClient"].ToString(),
        PrenomClient = reader["PrenomClient"].ToString(),
        EmailClient = reader["EmailClient"].ToString(),
        VehiculeImmatriculation = reader["VehiculeImmatriculation"].ToString(),
        VehiculeDescription = reader["VehiculeDescription"].ToString()
    };
}

private void AddParameters(SqlCommand cmd, Location location)
{
    cmd.Parameters.AddWithValue("@IdClient", location.IdClient);
    cmd.Parameters.AddWithValue("@IdVehicule", location.IdVehicule);
    cmd.Parameters.AddWithValue("@IdEmploye", (object)location.IdEmploye ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@DateDebut", location.DateDebut);
    cmd.Parameters.AddWithValue("@DateFin", location.DateFin);
    cmd.Parameters.AddWithValue("@LieuDepart", location.LieuDepart);
    cmd.Parameters.AddWithValue("@LieuRetour", location.LieuRetour);
    cmd.Parameters.AddWithValue("@KilometrageDepart", location.KilometrageDepart);
    cmd.Parameters.AddWithValue("@MontantJours", location.MontantJours);
    cmd.Parameters.AddWithValue("@MontantCaution", location.MontantCaution);
    cmd.Parameters.AddWithValue("@MontantTotal", location.MontantTotal);
    cmd.Parameters.AddWithValue("@MontantPaye", location.MontantPaye);
    cmd.Parameters.AddWithValue("@Statut", location.Statut);
    cmd.Parameters.AddWithValue("@QRCode", (object)location.QRCode ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Observations", (object)location.Observations ?? DBNull.Value);
}
    }
}