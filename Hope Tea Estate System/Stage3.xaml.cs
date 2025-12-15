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
    /// Interaction logic for Stage3.xaml
    /// </summary>
    public partial class Stage3 : Window
    {
        public Stage3()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Stages s1 = new Stages();
            s1.Show();
            this.Hide();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Level2 lvl1 = new Level2();

            double Input = Convert.ToDouble(txtIW.Text);
            double bfilter = Convert.ToDouble(txtBFW.Text);
            double afilter = Convert.ToDouble(txtAFW1.Text);
            double output = Convert.ToDouble(txtOW.Text);

            int result = lvl1.insert(Input, bfilter, afilter, output);


            if (result > 0)
            {
                MessageBox.Show("Stage Data Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Error! Data Not Inserted");
            }
        }
    }
}
