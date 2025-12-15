using System;
using System.Collections.Generic;
using System.Data;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Hope_Tea_Estate_System
{
    public partial class Stage1 : Window
    {
        public Stage1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            txtDW.Clear();
            txtFW.Clear();
            txtIW.Clear();
            txtOW.Clear();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Stages s = new Stages();
            s.Show();
            this.Hide();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Level lvl1 = new Level();

            double Input = Convert.ToDouble(txtIW.Text);
            double filterd = Convert.ToDouble(txtFW.Text);
            double dried = Convert.ToDouble(txtDW.Text);
            double output = Convert.ToDouble(txtOW.Text);

            int result = lvl1.insert(Input, filterd, dried, output);
  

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

