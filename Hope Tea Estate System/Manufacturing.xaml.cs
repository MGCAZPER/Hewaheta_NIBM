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
    /// Interaction logic for Manufacturing.xaml
    /// </summary>
    public partial class Manufacturing : Window
    {
        public Manufacturing()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ManagerPage mp = new ManagerPage();
            mp.Show();
            this.Hide();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Class1 c1 = new Class1();
            c1.proQ = Convert.ToDouble(txtProq.Text);
            c1.MV = Convert.ToDouble(txtMv.Text);
            c1.CalculateTotal();
            txtTP.Text = c1.Tp.ToString();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Hide();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            txtTot.Clear();
            txtTP.Clear();
            txtMv.Clear();
            txtProq.Clear();
        }
    }
}
