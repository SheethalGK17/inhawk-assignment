using System.Configuration;
using MySql.Data.MySqlClient;

namespace PersonManagementSystem.DAL
{
    public static class Db
    {
        public static MySqlConnection CreateConnection()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
            return new MySqlConnection(connectionString);
        }
    }
}
