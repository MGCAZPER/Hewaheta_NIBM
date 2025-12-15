using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hope_Tea_Estate_System
{
    public class Level3
    {
        public int insert(double Input, double bfilter, double afilter, double output)
        {
            db_connection db = new db_connection();
            var con = db.connectDB();
            con.Open();
            string sql = "INSERT INTO level3 (Input,bfilter,afilter,output) VALUES (Input,filterd,dried,output)";
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Input", Input);
            cmd.Parameters.AddWithValue("@bfilter", bfilter);
            cmd.Parameters.AddWithValue("@afilter", afilter);
            cmd.Parameters.AddWithValue("@output", output);
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}
