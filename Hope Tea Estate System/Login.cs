using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Hope_Tea_Estate_System
{
    public class Login
    {
        public string GetRole(string usr, string pass)
        {
            db_connection db = new db_connection();

            using (MySqlConnection con = db.connectDB())
            {
                con.Open();

                string sql = "SELECT role FROM accounts WHERE usr=@usr AND pass=@pass LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@usr", usr);
                cmd.Parameters.AddWithValue("@pass", pass);

                object role = cmd.ExecuteScalar();
                return role == null ? "" : role.ToString();
            }
        }
        
    }
}
