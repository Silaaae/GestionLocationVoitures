using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class UtilisateurRepository : IUtilisateurRepository
    {
        public List<Utilisateur> GetAll()
        {
            List<Utilisateur> utilisateurs = new List<Utilisateur>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Utilisateurs ORDER BY Nom, Prenom";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    utilisateurs.Add(MapToUtilisateur(reader));
                }
            }
            return utilisateurs;
        }

        public Utilisateur GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Utilisateurs WHERE IdUtilisateur = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToUtilisateur(reader);
                }
            }
            return null;
        }

        public bool Add(Utilisateur entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Utilisateurs (Nom, Prenom, Email, MotDePasse, 
                                Role, Telephone, Actif)
                                VALUES (@Nom, @Prenom, @Email, @MotDePasse, @Role, @Telephone, @Actif)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Utilisateur entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Utilisateurs SET Nom=@Nom, Prenom=@Prenom, Email=@Email,
                                MotDePasse=@MotDePasse, Role=@Role, Telephone=@Telephone, Actif=@Actif
                                WHERE IdUtilisateur=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdUtilisateur);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Utilisateurs SET Actif = 0 WHERE IdUtilisateur = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Utilisateur Authenticate(string email, string motDePasse)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT * FROM Utilisateurs 
                                WHERE Email = @Email AND MotDePasse = @MotDePasse AND Actif = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@MotDePasse", motDePasse);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var utilisateur = MapToUtilisateur(reader);
                    reader.Close();
                    UpdateDerniereConnexion(utilisateur.IdUtilisateur);
                    return utilisateur;
                }
            }
            return null;
        }

        public Utilisateur GetByEmail(string email)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Utilisateurs WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToUtilisateur(reader);
                }
            }
            return null;
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Utilisateurs WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<Utilisateur> GetByRole(string role)
        {
            List<Utilisateur> utilisateurs = new List<Utilisateur>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT * FROM Utilisateurs 
                                WHERE Role = @Role AND Actif = 1 
                                ORDER BY Nom, Prenom";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Role", role);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    utilisateurs.Add(MapToUtilisateur(reader));
                }
            }
            return utilisateurs;
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Utilisateurs WHERE Actif = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private void UpdateDerniereConnexion(int idUtilisateur)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Utilisateurs SET DerniereConnexion = GETDATE() 
                                WHERE IdUtilisateur = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", idUtilisateur);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Utilisateur MapToUtilisateur(SqlDataReader reader)
        {
            return new Utilisateur
            {
                IdUtilisateur = (int)reader["IdUtilisateur"],
                Nom = reader["Nom"].ToString(),
                Prenom = reader["Prenom"].ToString(),
                Email = reader["Email"].ToString(),
                MotDePasse = reader["MotDePasse"].ToString(),
                Role = reader["Role"].ToString(),
                Telephone = reader["Telephone"] != DBNull.Value ? reader["Telephone"].ToString() : null,
                Actif = (bool)reader["Actif"],
                DateCreation = (DateTime)reader["DateCreation"],
                DerniereConnexion = reader["DerniereConnexion"] != DBNull.Value
                    ? (DateTime?)reader["DerniereConnexion"]
                    : null
            };
        }

        private void AddParameters(SqlCommand cmd, Utilisateur utilisateur)
        {
            cmd.Parameters.AddWithValue("@Nom", utilisateur.Nom);
            cmd.Parameters.AddWithValue("@Prenom", utilisateur.Prenom);
            cmd.Parameters.AddWithValue("@Email", utilisateur.Email);
            cmd.Parameters.AddWithValue("@MotDePasse", utilisateur.MotDePasse);
            cmd.Parameters.AddWithValue("@Role", utilisateur.Role);
            cmd.Parameters.AddWithValue("@Telephone", (object)utilisateur.Telephone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Actif", utilisateur.Actif);
        }
    }
}