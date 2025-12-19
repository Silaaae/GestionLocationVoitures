using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL.Models;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class VehiculeRepository
    {
        // ==========================
        // GET ALL
        // ==========================
        public List<Vehicule> GetAll()
        {
            var list = new List<Vehicule>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT v.*, t.Libelle, t.Description, t.Actif 
                      FROM Vehicules v
                      LEFT JOIN TypeVehicules t ON v.IdTypeVehicule = t.IdTypeVehicule", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var vehicule = new Vehicule
                        {
                            IdVehicule = (int)reader["IdVehicule"],
                            Matricule = reader["Matricule"].ToString(),
                            Marque = reader["Marque"].ToString(),
                            Modele = reader["Modele"].ToString(),
                            Annee = (int)reader["Annee"],
                            Couleur = reader["Couleur"] as string,
                            Kilometrage = (int)reader["Kilometrage"],
                            PrixJour = (decimal)reader["PrixJour"],
                           
                            Disponible = (bool)reader["Disponible"],
                            DateCreation = (DateTime)reader["DateCreation"],

                            TypeVehicule = new TypeVehicule
                            {
                                IdTypeVehicule = (int)reader["IdTypeVehicule"],
                                Libelle = reader["Libelle"].ToString(),
                                Description = reader["Description"] as string,
                                Actif = (bool)reader["Actif"]
                            }
                        };

                        list.Add(vehicule);
                    }
                }
            }

            return list;
        }

        // ==========================
        // GET BY ID
        // ==========================
        public Vehicule GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT v.*, t.Libelle, t.Description, t.Actif 
                      FROM Vehicules v
                      LEFT JOIN TypeVehicules t ON v.IdTypeVehicule = t.IdTypeVehicule
                      WHERE v.IdVehicule = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Vehicule
                        {
                            IdVehicule = (int)reader["IdVehicule"],
                            Matricule = reader["Matricule"].ToString(),
                            Marque = reader["Marque"].ToString(),
                            Modele = reader["Modele"].ToString(),
                            Annee = (int)reader["Annee"],
                            Couleur = reader["Couleur"] as string,
                            Kilometrage = (int)reader["Kilometrage"],
                            PrixJour = (decimal)reader["PrixJour"],
                            IdTypeVehicule = (int)reader["IdTypeVehicule"],
                            Disponible = (bool)reader["Disponible"],
                            DateCreation = (DateTime)reader["DateCreation"],

                            TypeVehicule = new TypeVehicule
                            {
                                IdTypeVehicule = (int)reader["IdTypeVehicule"],
                                Libelle = reader["Libelle"].ToString(),
                                Description = reader["Description"] as string,
                                Actif = (bool)reader["Actif"]
                            }
                        };
                    }
                }
            }

            return null;
        }
        public void Add(Vehicule vehicule)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                INSERT INTO Vehicules 
                (Matricule, Marque, Modele, Annee, Couleur, Kilometrage, PrixJour,  Disponible)
                VALUES 
                (@Matricule, @Marque, @Modele, @Annee, @Couleur, @Kilometrage, @PrixJour,  @Disponible)";

                cmd.Parameters.AddWithValue("@Matricule", vehicule.Matricule);
                cmd.Parameters.AddWithValue("@Marque", vehicule.Marque);
                cmd.Parameters.AddWithValue("@Modele", vehicule.Modele);
                cmd.Parameters.AddWithValue("@Annee", vehicule.Annee);
                cmd.Parameters.AddWithValue("@Couleur", vehicule.Couleur ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Kilometrage", vehicule.Kilometrage);
                cmd.Parameters.AddWithValue("@PrixJour", vehicule.PrixJour);
                cmd.Parameters.AddWithValue("@IdTypeVehicule", vehicule.IdTypeVehicule);
                cmd.Parameters.AddWithValue("@Disponible", vehicule.Disponible);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
