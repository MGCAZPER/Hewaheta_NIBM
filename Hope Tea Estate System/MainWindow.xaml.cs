using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Hope_Tea_Estate_System
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
 
            Login login = new Login();

            string role = login.GetRole(TxtUsr.Text, TxtPass.Password);

            if (role == "MANAGER")
            {
                ManagerPage m = new ManagerPage();
                m.Show();
                this.Hide();
            }
            else if (role == "SUPERVISOR")
            {
                StaffPage s =new StaffPage();
                s.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username, Password, or Role");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
           
        }

        private void TxtUsr_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
