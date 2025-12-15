using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hope_Tea_Estate_System
{
    public class Accountsdb
    {
        public int insert(string empName, int empAge, string empID, string email, int tel, int NIC, string usr,string pass,string Role)
        {
            db_connection db = new db_connection();
            var con = db.connectDB();
            con.Open();
            string sql = "INSERT INTO accounts (empName, empAge, empID,email, tel, NIC, usr,pass,Role) VALUES (@empName, @empAge, @empID,@email, @tel, @NIC, @usr,@pass,@Role)";
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@empName", empName);
            cmd.Parameters.AddWithValue("@empAge", empAge);
            cmd.Parameters.AddWithValue("@empID", empID);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@tel", tel);
            cmd.Parameters.AddWithValue("@NIC", NIC);
            cmd.Parameters.AddWithValue("@usr", usr);
            cmd.Parameters.AddWithValue("@pass", pass);
            cmd.Parameters.AddWithValue("@Role", Role);
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}
