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
    /// Interaction logic for ManagerAccount.xaml
    /// </summary>
    public partial class ManagerAccount : Window
    {
        public ManagerAccount()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            ManagerPage mp = new ManagerPage();
            mp.Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NewAccount na = new NewAccount();
            na.Show();
            this.Hide();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
