using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hope_Tea_Estate_System
{
    public class Level2
    {
        public int insert(double Input, double bfried, double afried, double output)
        {
            db_connection db = new db_connection();
            var con = db.connectDB();
            con.Open();
            string sql = "INSERT INTO level2 (Input,bfired,afried,output) VALUES (@Input,@bfired,@afried,@output)";
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Input", Input);
            cmd.Parameters.AddWithValue("@bfired", bfried);
            cmd.Parameters.AddWithValue("@afried", afried);
            cmd.Parameters.AddWithValue("@output", output);
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}
