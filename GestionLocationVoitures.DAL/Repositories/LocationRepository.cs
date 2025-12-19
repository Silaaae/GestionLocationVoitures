using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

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
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Locations";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Location
                        {
                            IdLocation = (int)reader["IdLocation"],
                            IdClient = (int)reader["IdClient"],
                            IdVehicule = (int)reader["IdVehicule"],
                            DateDebut = (DateTime)reader["DateDebut"],
                            DateFin = (DateTime)reader["DateFin"],
                            PrixTotal = (decimal)reader["PrixTotal"],
                            Statut = reader["Statut"].ToString(),
                            DateCreation = (DateTime)reader["DateCreation"]
                        });
                    }
                }
            }
            return list;
        }

        public Location GetById(int id)
        {
            return GetAll().FirstOrDefault(l => l.IdLocation == id);
        }

        public void Add(Location location)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Locations (IdClient, IdVehicule, DateDebut, DateFin, PrixTotal, Statut)
                    VALUES (@IdClient, @IdVehicule, @DateDebut, @DateFin, @PrixTotal, @Statut)";
                cmd.Parameters.AddWithValue("@IdClient", location.IdClient);
                cmd.Parameters.AddWithValue("@IdVehicule", location.IdVehicule);
                cmd.Parameters.AddWithValue("@DateDebut", location.DateDebut);
                cmd.Parameters.AddWithValue("@DateFin", location.DateFin);
                cmd.Parameters.AddWithValue("@PrixTotal", location.PrixTotal);
                cmd.Parameters.AddWithValue("@Statut", location.Statut);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Location location)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    UPDATE Locations
                    SET IdClient=@IdClient,
                        IdVehicule=@IdVehicule,
                        DateDebut=@DateDebut,
                        DateFin=@DateFin,
                        PrixTotal=@PrixTotal,
                        Statut=@Statut
                    WHERE IdLocation=@Id";
                cmd.Parameters.AddWithValue("@Id", location.IdLocation);
                cmd.Parameters.AddWithValue("@IdClient", location.IdClient);
                cmd.Parameters.AddWithValue("@IdVehicule", location.IdVehicule);
                cmd.Parameters.AddWithValue("@DateDebut", location.DateDebut);
                cmd.Parameters.AddWithValue("@DateFin", location.DateFin);
                cmd.Parameters.AddWithValue("@PrixTotal", location.PrixTotal);
                cmd.Parameters.AddWithValue("@Statut", location.Statut);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Locations WHERE IdLocation=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
