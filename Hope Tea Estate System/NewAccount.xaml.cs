using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hope_Tea_Estate_System
{
    /// <summary>
    /// Interaction logic for NewAccount.xaml
    /// </summary>
    public partial class NewAccount : Window
    {
        public NewAccount()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ManagerAccount ma = new ManagerAccount();
            ma.Show();
            this.Hide();
        }

        private void txtTel_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            Accountsdb obj = new Accountsdb();
            string empname = txtname.Text;
            int empAge = (int)Convert.ToInt64(txtAge.Text);
            string empID = txtMID.Text;
            string email = txtEmail.Text;
            int tel = (int)Convert.ToInt64(txtTel.Text);
            int NIC = (int)Convert.ToInt64(txtNIC.Text);
            string usr = txtUsr.Text;
            string pass = txtPass.Text;
            string Role = cmbRole.Text;

            int result = obj.insert(empname, empAge, empID, email, tel, NIC, usr, pass, Role);
            if (result > 0)
            {
                MessageBox.Show("Account Created Successfully");
            }
            else
            {
                MessageBox.Show("Error! Account Not Created");
            }

        }
    }
}
