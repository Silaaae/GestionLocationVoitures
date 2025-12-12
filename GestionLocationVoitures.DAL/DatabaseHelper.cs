using System.Data.SqlClient;

namespace GestionLocationVoitures.DAL
{
    public class DatabaseHelper
    {
        private static string connectionString =
    "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionLocationVoitures;Integrated Security=True;TrustServerCertificate=True";


        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static void SetConnectionString(string connString)
        {
            connectionString = connString;
        }

        public static string GetConnectionString()
        {
            return connectionString;
        }
    }
}