using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using GestionLocationVoitures.DAL;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class ClientRepository : IClientRepository
    {
        public List<Client> GetAll()
        {
            List<Client> clients = new List<Client>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Clients ORDER BY Nom, Prenom";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clients.Add(MapToClient(reader));
                }
            }
            return clients;
        }

        public Client GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Clients WHERE IdClient = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToClient(reader);
                }
            }
            return null;
        }

        public bool Add(Client entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Clients (Nom, Prenom, Email, MotDePasse, Telephone, 
                                Adresse, Ville, CodePostal, NumeroPermis, DateNaissance, Actif)
                                VALUES (@Nom, @Prenom, @Email, @MotDePasse, @Telephone, @Adresse, 
                                @Ville, @CodePostal, @NumeroPermis, @DateNaissance, @Actif)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Client entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Clients SET Nom=@Nom, Prenom=@Prenom, Email=@Email, 
                                MotDePasse=@MotDePasse, Telephone=@Telephone, Adresse=@Adresse,
                                Ville=@Ville, CodePostal=@CodePostal, NumeroPermis=@NumeroPermis,
                                DateNaissance=@DateNaissance, Actif=@Actif
                                WHERE IdClient=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdClient);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Clients SET Actif = 0 WHERE IdClient = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Client GetByEmail(string email)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Clients WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToClient(reader);
                }
            }
            return null;
        }

        public Client Authenticate(string email, string motDePasse)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT * FROM Clients 
                                WHERE Email = @Email AND MotDePasse = @MotDePasse AND Actif = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@MotDePasse", motDePasse);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToClient(reader);
                }
            }
            return null;
        }

        public Client GetByNumeroPermis(string numeroPermis)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Clients WHERE NumeroPermis = @NumeroPermis";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NumeroPermis", numeroPermis);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToClient(reader);
                }
            }
            return null;
        }

        public List<Client> Search(string searchTerm)
        {
            List<Client> clients = new List<Client>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT * FROM Clients 
                                WHERE Nom LIKE @Search OR Prenom LIKE @Search 
                                OR Email LIKE @Search OR Telephone LIKE @Search
                                OR NumeroPermis LIKE @Search
                                ORDER BY Nom, Prenom";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clients.Add(MapToClient(reader));
                }
            }
            return clients;
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Clients WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool NumeroPermisExists(string numeroPermis)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Clients WHERE NumeroPermis = @NumeroPermis";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NumeroPermis", numeroPermis);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Clients WHERE Actif = 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private Client MapToClient(SqlDataReader reader)
        {
            return new Client
            {
                IdClient = (int)reader["IdClient"],
                Nom = reader["Nom"].ToString(),
                Prenom = reader["Prenom"].ToString(),
                Email = reader["Email"].ToString(),
                MotDePasse = reader["MotDePasse"].ToString(),
                Telephone = reader["Telephone"].ToString(),
                Adresse = reader["Adresse"]?.ToString(),
                Ville = reader["Ville"]?.ToString(),
                CodePostal = reader["CodePostal"]?.ToString(),
                NumeroPermis = reader["NumeroPermis"].ToString(),
                DateNaissance = (DateTime)reader["DateNaissance"],
                DateInscription = (DateTime)reader["DateInscription"],
                Actif = (bool)reader["Actif"]
            };
        }

        private void AddParameters(SqlCommand cmd, Client client)
        {
            cmd.Parameters.AddWithValue("@Nom", client.Nom);
            cmd.Parameters.AddWithValue("@Prenom", client.Prenom);
            cmd.Parameters.AddWithValue("@Email", client.Email);
            cmd.Parameters.AddWithValue("@MotDePasse", client.MotDePasse);
            cmd.Parameters.AddWithValue("@Telephone", client.Telephone);
            cmd.Parameters.AddWithValue("@Adresse", (object)client.Adresse ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ville", (object)client.Ville ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CodePostal", (object)client.CodePostal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NumeroPermis", client.NumeroPermis);
            cmd.Parameters.AddWithValue("@DateNaissance", client.DateNaissance);
            cmd.Parameters.AddWithValue("@Actif", client.Actif);
        }
    }
}