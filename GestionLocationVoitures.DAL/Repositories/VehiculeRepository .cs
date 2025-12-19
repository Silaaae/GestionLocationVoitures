using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class VehiculeRepository
    {
        public List<Vehicule> GetAll()
        {
            var list = new List<Vehicule>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM Vehicules";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Vehicule
                        {
                            IdVehicule = (int)reader["IdVehicule"],
                            Matricule = reader["Matricule"].ToString(),
                            Marque = reader["Marque"].ToString(),
                            Modele = reader["Modele"].ToString(),
                            Annee = (int)reader["Annee"],
                            Couleur = reader["Couleur"]?.ToString(),
                            Kilometrage = reader["Kilometrage"] != DBNull.Value ? (int)reader["Kilometrage"] : 0,
                            PrixJour = (decimal)reader["PrixJour"],
                            //IdTypeVehicule = (int)reader["IdTypeVehicule"],
                            Disponible = (bool)reader["Disponible"],
                            DateCreation = (DateTime)reader["DateCreation"]
                        });
                    }
                }
            }
            return list;
        }

        public Vehicule GetById(int id)
        {
            return GetAll().FirstOrDefault(v => v.IdVehicule == id);
        }

        public void Add(Vehicule v)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Vehicules 
                    (Matricule, Marque, Modele, Annee, Couleur, Kilometrage, PrixJour, Disponible)
                    VALUES 
                    (@Matricule, @Marque, @Modele, @Annee, @Couleur, @Kilometrage, @PrixJour, @Disponible)";
                cmd.Parameters.AddWithValue("@Matricule", v.Matricule);
                cmd.Parameters.AddWithValue("@Marque", v.Marque);
                cmd.Parameters.AddWithValue("@Modele", v.Modele);
                cmd.Parameters.AddWithValue("@Annee", v.Annee);
                cmd.Parameters.AddWithValue("@Couleur", (object)v.Couleur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Kilometrage", v.Kilometrage);
                cmd.Parameters.AddWithValue("@PrixJour", v.PrixJour);
                //cmd.Parameters.AddWithValue("@IdTypeVehicule", v.IdTypeVehicule);
                cmd.Parameters.AddWithValue("@Disponible", v.Disponible);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Vehicule v)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    UPDATE Vehicules
                    SET Matricule=@Matricule,
                        Marque=@Marque,
                        Modele=@Modele,
                        Annee=@Annee,
                        Couleur=@Couleur,
                        Kilometrage=@Kilometrage,
                        PrixJour=@PrixJour,
                        
                        Disponible=@Disponible
                    WHERE IdVehicule=@Id";
                cmd.Parameters.AddWithValue("@Id", v.IdVehicule);
                cmd.Parameters.AddWithValue("@Matricule", v.Matricule);
                cmd.Parameters.AddWithValue("@Marque", v.Marque);
                cmd.Parameters.AddWithValue("@Modele", v.Modele);
                cmd.Parameters.AddWithValue("@Annee", v.Annee);
                cmd.Parameters.AddWithValue("@Couleur", (object)v.Couleur ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Kilometrage", v.Kilometrage);
                cmd.Parameters.AddWithValue("@PrixJour", v.PrixJour);
                //cmd.Parameters.AddWithValue("@IdTypeVehicule", v.IdTypeVehicule);
                cmd.Parameters.AddWithValue("@Disponible", v.Disponible);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Vehicules WHERE IdVehicule=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
