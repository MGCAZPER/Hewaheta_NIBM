
using MySql.Data.MySqlClient;

namespace Hope_Tea_Estate_System
{
    public class db_connection
    {
        public MySqlConnection connectDB()
        {
            string parameters = "server=localhost;database=hewaheta;uid=root;pwd=;";
            MySqlConnection con=new MySqlConnection(parameters);
            return con;
        }
    }
}
