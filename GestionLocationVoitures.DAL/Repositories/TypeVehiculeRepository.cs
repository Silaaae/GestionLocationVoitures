using GestionLocationVoitures.DAL;
using GestionLocationVoitures.DAL.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

public class TypeVehiculeRepository
{
    

    public List<TypeVehicule> GetAll()
    {
        var list = new List<TypeVehicule>();
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM TypeVehicules";

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new TypeVehicule
                    {
                        IdTypeVehicule = (int)reader["IdTypeVehicule"],
                        Libelle = reader["Libelle"].ToString(),
                        Description = reader["Description"].ToString(),
                        Actif = (bool)reader["Actif"]
                    });
                }
            }
        }
        return list;
    }

    public void Add(TypeVehicule type)
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO TypeVehicules (Libelle, Description, Actif)
                VALUES (@Libelle, @Description, @Actif)";
            cmd.Parameters.AddWithValue("@Libelle", type.Libelle);
            cmd.Parameters.AddWithValue("@Description", type.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Actif", type.Actif);
            cmd.ExecuteNonQuery();
        }
    }

    public TypeVehicule GetById(int id)
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM TypeVehicules WHERE IdTypeVehicule = @Id";
            cmd.Parameters.AddWithValue("@Id", id);

            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new TypeVehicule
                    {
                        IdTypeVehicule = (int)reader["IdTypeVehicule"],
                        Libelle = reader["Libelle"].ToString(),
                        Description = reader["Description"].ToString(),
                        Actif = (bool)reader["Actif"]
                    };
                }
            }
        }
        return null;
    }

    public void Update(TypeVehicule type)
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE TypeVehicules
                SET Libelle=@Libelle, Description=@Description, Actif=@Actif
                WHERE IdTypeVehicule=@Id";
            cmd.Parameters.AddWithValue("@Libelle", type.Libelle);
            cmd.Parameters.AddWithValue("@Description", type.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Actif", type.Actif);
            cmd.Parameters.AddWithValue("@Id", type.IdTypeVehicule);
            cmd.ExecuteNonQuery();
        }
    }

    public void Delete(int id)
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM TypeVehicules WHERE IdTypeVehicule=@Id";
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
