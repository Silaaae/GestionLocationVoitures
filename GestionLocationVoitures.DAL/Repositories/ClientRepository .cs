using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GestionLocationVoitures.DAL.Repositories
{
    public class ClientRepository
    {
        public List<Client> GetAll()
        {
            var clients = new List<Client>();
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("SELECT * FROM Clients ORDER BY Nom, Prenom", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                clients.Add(MapToClient(reader));
            return clients;
        }

        public Client GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("SELECT * FROM Clients WHERE IdClient=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) return MapToClient(reader);
            return null;
        }

        public Client Authenticate(string email, string motDePasse)
        {
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("SELECT * FROM Clients WHERE Email=@Email AND MotDePasse=@MotDePasse", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@MotDePasse", motDePasse);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) return MapToClient(reader);
            return null;
        }

        public List<Client> Search(string keyword)
        {
            var clients = new List<Client>();
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand(
                "SELECT * FROM Clients WHERE Nom LIKE @kw OR Prenom LIKE @kw OR Email LIKE @kw ORDER BY Nom, Prenom", conn);
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                clients.Add(MapToClient(reader));
            return clients;
        }

        public bool EmailExists(string email)
        {
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM Clients WHERE Email=@Email", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        public int CountActifs()
        {
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM Clients WHERE Actif=1", conn);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Add(Client client)
        {
            using var conn = DatabaseHelper.GetConnection();
            string query = @"INSERT INTO Clients
                     (Nom, Prenom, Email, MotDePasse, Telephone, Adresse, Ville, 
                      CodePostal, NumeroPermis, DateNaissance, DateInscription, Actif)
                     VALUES
                     (@Nom, @Prenom, @Email, @MotDePasse, @Telephone, @Adresse, @Ville,
                      @CodePostal, @NumeroPermis, @DateNaissance, @DateInscription, @Actif)";
            var cmd = new SqlCommand(query, conn);
            AddParameters(cmd, client);
            client.DateInscription = DateTime.Now;
            client.Actif = true;
            cmd.Parameters.AddWithValue("@DateInscription", client.DateInscription);
            cmd.Parameters.AddWithValue("@Actif", client.Actif);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Update(Client client)
        {
            using var conn = DatabaseHelper.GetConnection();
            string query = @"UPDATE Clients SET Nom=@Nom, Prenom=@Prenom, Email=@Email,
                     MotDePasse=@MotDePasse, Telephone=@Telephone, Adresse=@Adresse,
                     Ville=@Ville, CodePostal=@CodePostal, NumeroPermis=@NumeroPermis,
                     DateNaissance=@DateNaissance, Actif=@Actif
                     WHERE IdClient=@Id";
            var cmd = new SqlCommand(query, conn);
            AddParameters(cmd, client);
            cmd.Parameters.AddWithValue("@Actif", client.Actif);
            cmd.Parameters.AddWithValue("@Id", client.IdClient);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            var cmd = new SqlCommand("DELETE FROM Clients WHERE IdClient=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private void AddParameters(SqlCommand cmd, Client c)
        {
            cmd.Parameters.AddWithValue("@Nom", c.Nom);
            cmd.Parameters.AddWithValue("@Prenom", c.Prenom);
            cmd.Parameters.AddWithValue("@Email", c.Email);
            cmd.Parameters.AddWithValue("@MotDePasse", c.MotDePasse);
            cmd.Parameters.AddWithValue("@Telephone", c.Telephone);
            cmd.Parameters.AddWithValue("@Adresse", (object)c.Adresse ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ville", (object)c.Ville ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CodePostal", (object)c.CodePostal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NumeroPermis", c.NumeroPermis);
            cmd.Parameters.AddWithValue("@DateNaissance", c.DateNaissance);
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
    }
}
