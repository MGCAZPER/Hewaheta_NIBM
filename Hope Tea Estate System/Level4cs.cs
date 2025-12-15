using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hope_Tea_Estate_System
{
    public class Level4cs
    {
        public int insert(double Input, string catagory, double proweight)
        {
            db_connection db = new db_connection();
            var con = db.connectDB();
            con.Open();
            string sql = "INSERT INTO level4 (Input,catagory,proweight) VALUES (@Input,@catagory,@proweight)";
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Input", Input);
            cmd.Parameters.AddWithValue("@catagory", catagory);
            cmd.Parameters.AddWithValue("@proweight",proweight);
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}
