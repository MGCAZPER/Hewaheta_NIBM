
using MySql.Data.MySqlClient;

namespace Hope_Tea_Estate_System
{
    public class Level
    {
        // Level 1
        public int insert(double Input, double filterd, double dried, double output )
        {
            db_connection db = new db_connection();
            var con = db.connectDB();
            con.Open();
            string sql = "INSERT INTO level1 (Input,filterd,dried,output) VALUES (Input,filterd,dried,output)";
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Input", Input);
            cmd.Parameters.AddWithValue("@filterd", filterd);
            cmd.Parameters.AddWithValue("@dried", dried);
            cmd.Parameters.AddWithValue("@output",output);
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}