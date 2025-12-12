using GestionLocationVoitures.DAL.Interfaces;
using GestionLocationVoitures.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestionLocationVoitures.DAL;
namespace GestionLocationVoitures.DAL.Repositories
{
    public class TypeVehiculeRepository : ITypeVehiculeRepository
    {
        public List<TypeVehicule> GetAll()
        {
            List<TypeVehicule> types = new List<TypeVehicule>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM TypesVehicules ORDER BY Nom";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    types.Add(MapToTypeVehicule(reader));
                }
            }
            return types;
        }

        public TypeVehicule GetById(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM TypesVehicules WHERE IdTypeVehicule = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToTypeVehicule(reader);
                }
            }
            return null;
        }

        public bool Add(TypeVehicule entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO TypesVehicules (Nom, Description, TarifJournalier, 
                                TarifHebdomadaire, TarifMensuel, Caution, NombrePassagers)
                                VALUES (@Nom, @Description, @TarifJournalier, @TarifHebdomadaire, 
                                @TarifMensuel, @Caution, @NombrePassagers)";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(TypeVehicule entity)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE TypesVehicules SET Nom=@Nom, Description=@Description, 
                                TarifJournalier=@TarifJournalier, TarifHebdomadaire=@TarifHebdomadaire, 
                                TarifMensuel=@TarifMensuel, Caution=@Caution, NombrePassagers=@NombrePassagers
                                WHERE IdTypeVehicule=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, entity);
                cmd.Parameters.AddWithValue("@Id", entity.IdTypeVehicule);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM TypesVehicules WHERE IdTypeVehicule = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public TypeVehicule GetByNom(string nom)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM TypesVehicules WHERE Nom = @Nom";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nom", nom);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToTypeVehicule(reader);
                }
            }
            return null;
        }

        public int CountActifs()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM TypesVehicules";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private TypeVehicule MapToTypeVehicule(SqlDataReader reader)
        {
            return new TypeVehicule
            {
                IdTypeVehicule = (int)reader["IdTypeVehicule"],
                Nom = reader["Nom"].ToString(),
                Description = reader["Description"]?.ToString(),
                TarifJournalier = (decimal)reader["TarifJournalier"],
                TarifHebdomadaire = reader["TarifHebdomadaire"] as decimal?,
                TarifMensuel = reader["TarifMensuel"] as decimal?,
                Caution = (decimal)reader["Caution"],
                NombrePassagers = (int)reader["NombrePassagers"],
                DateCreation = (DateTime)reader["DateCreation"]
            };
        }

        private void AddParameters(SqlCommand cmd, TypeVehicule type)
        {
            cmd.Parameters.AddWithValue("@Nom", type.Nom);
            cmd.Parameters.AddWithValue("@Description", (object)type.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TarifJournalier", type.TarifJournalier);
            cmd.Parameters.AddWithValue("@TarifHebdomadaire", (object)type.TarifHebdomadaire ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TarifMensuel", (object)type.TarifMensuel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Caution", type.Caution);
            cmd.Parameters.AddWithValue("@NombrePassagers", type.NombrePassagers);
        }
    }
}