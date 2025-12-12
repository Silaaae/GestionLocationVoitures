using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL;
namespace GestionLocationVoitures.DAL.Repositories
{
    public class VehiculeRepository : IVehiculeRepository
    {
        public List<Vehicule> GetAll()
        {
            List<Vehicule> vehicules = new List<Vehicule>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                ORDER BY v.Marque, v.Modele";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    vehicules.Add(MapToVehicule(reader));
                }
            }
            return vehicules;
        }

        public Vehicule GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                WHERE v.IdVehicule = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToVehicule(reader);
                }
            }
            return null;
        }

        public bool Add(Vehicule entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Vehicules (IdTypeVehicule, Immatriculation, Marque, Modele, 
                                Annee, Couleur, Kilometrage, NumeroChassis, Carburant, Transmission, 
                                Climatisation, GPS, Statut, ImageURL, DateAchat, DateMiseEnService, PrixAchat)
                                VALUES (@IdTypeVehicule, @Immatriculation, @Marque, @Modele, @Annee, 
                                @Couleur, @Kilometrage, @NumeroChassis, @Carburant, @Transmission, 
                                @Climatisation, @GPS, @Statut, @ImageURL, @DateAchat, @DateMiseEnService, @PrixAchat)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Vehicule entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Vehicules SET IdTypeVehicule=@IdTypeVehicule, 
                                Immatriculation=@Immatriculation, Marque=@Marque, Modele=@Modele, 
                                Annee=@Annee, Couleur=@Couleur, Kilometrage=@Kilometrage, 
                                NumeroChassis=@NumeroChassis, Carburant=@Carburant, 
                                Transmission=@Transmission, Climatisation=@Climatisation, 
                                GPS=@GPS, Statut=@Statut, ImageURL=@ImageURL, DateAchat=@DateAchat, 
                                DateMiseEnService=@DateMiseEnService, PrixAchat=@PrixAchat
                                WHERE IdVehicule=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdVehicule);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Vehicules SET Statut = 'Indisponible' WHERE IdVehicule = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Vehicule> GetByStatut(string statut)
        {
            List<Vehicule> vehicules = new List<Vehicule>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                WHERE v.Statut = @Statut
                                ORDER BY v.Marque, v.Modele";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", statut);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    vehicules.Add(MapToVehicule(reader));
                }
            }
            return vehicules;
        }

        public List<Vehicule> GetDisponibles(DateTime dateDebut, DateTime dateFin)
        {
            List<Vehicule> vehicules = new List<Vehicule>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                WHERE v.Statut = 'Disponible'
                                AND v.IdVehicule NOT IN (
                                    SELECT IdVehicule FROM Locations 
                                    WHERE Statut IN ('Confirmee', 'En_Cours')
                                    AND ((@DateDebut BETWEEN DateDebut AND DateFin) 
                                    OR (@DateFin BETWEEN DateDebut AND DateFin)
                                    OR (DateDebut BETWEEN @DateDebut AND @DateFin))
                                )
                                ORDER BY tv.TarifJournalier, v.Marque";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DateDebut", dateDebut);
                cmd.Parameters.AddWithValue("@DateFin", dateFin);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    vehicules.Add(MapToVehicule(reader));
                }
            }
            return vehicules;
        }

        public List<Vehicule> GetByTypeVehicule(int idTypeVehicule)
        {
            List<Vehicule> vehicules = new List<Vehicule>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                WHERE v.IdTypeVehicule = @IdTypeVehicule
                                ORDER BY v.Marque, v.Modele";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdTypeVehicule", idTypeVehicule);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    vehicules.Add(MapToVehicule(reader));
                }
            }
            return vehicules;
        }

        public Vehicule GetByImmatriculation(string immatriculation)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT v.*, tv.Nom AS TypeVehiculeNom, tv.TarifJournalier 
                                FROM Vehicules v
                                INNER JOIN TypesVehicules tv ON v.IdTypeVehicule = tv.IdTypeVehicule
                                WHERE v.Immatriculation = @Immatriculation";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Immatriculation", immatriculation);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToVehicule(reader);
                }
            }
            return null;
        }

        public bool UpdateStatut(int idVehicule, string nouveauStatut)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Vehicules SET Statut = @Statut WHERE IdVehicule = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", nouveauStatut);
                cmd.Parameters.AddWithValue("@Id", idVehicule);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Vehicules WHERE Statut != 'Indisponible'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private Vehicule MapToVehicule(SqlDataReader reader)
        {
            return new Vehicule
            {
                IdVehicule = (int)reader["IdVehicule"],
                IdTypeVehicule = (int)reader["IdTypeVehicule"],
                Immatriculation = reader["Immatriculation"].ToString(),
                Marque = reader["Marque"].ToString(),
                Modele = reader["Modele"].ToString(),
                Annee = (int)reader["Annee"],
                Couleur = reader["Couleur"]?.ToString(),
                Kilometrage = (int)reader["Kilometrage"],
                NumeroChassis = reader["NumeroChassis"]?.ToString(),
                Carburant = reader["Carburant"]?.ToString(),
                Transmission = reader["Transmission"]?.ToString(),
                Climatisation = reader["Climatisation"] != DBNull.Value && (bool)reader["Climatisation"],
                GPS = reader["GPS"] != DBNull.Value && (bool)reader["GPS"],
                Statut = reader["Statut"].ToString(),
                ImageURL = reader["ImageURL"]?.ToString(),
                DateAchat = reader["DateAchat"] as DateTime?,
                DateMiseEnService = reader["DateMiseEnService"] as DateTime?,
                PrixAchat = reader["PrixAchat"] as decimal?,
                DateCreation = (DateTime)reader["DateCreation"],
                TypeVehiculeNom = reader["TypeVehiculeNom"].ToString(),
                TarifJournalier = (decimal)reader["TarifJournalier"]
            };
        }

        private void AddParameters(SqlCommand cmd, Vehicule vehicule)
        {
            cmd.Parameters.AddWithValue("@IdTypeVehicule", vehicule.IdTypeVehicule);
            cmd.Parameters.AddWithValue("@Immatriculation", vehicule.Immatriculation);
            cmd.Parameters.AddWithValue("@Marque", vehicule.Marque);
            cmd.Parameters.AddWithValue("@Modele", vehicule.Modele);
            cmd.Parameters.AddWithValue("@Annee", vehicule.Annee);
            cmd.Parameters.AddWithValue("@Couleur", (object)vehicule.Couleur ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Kilometrage", vehicule.Kilometrage);
            cmd.Parameters.AddWithValue("@NumeroChassis", (object)vehicule.NumeroChassis ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Carburant", (object)vehicule.Carburant ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Transmission", (object)vehicule.Transmission ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Climatisation", vehicule.Climatisation);
            cmd.Parameters.AddWithValue("@GPS", vehicule.GPS);
            cmd.Parameters.AddWithValue("@Statut", vehicule.Statut);
            cmd.Parameters.AddWithValue("@ImageURL", (object)vehicule.ImageURL ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateAchat", (object)vehicule.DateAchat ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateMiseEnService", (object)vehicule.DateMiseEnService ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PrixAchat", (object)vehicule.PrixAchat ?? DBNull.Value);
        }
    }
}
