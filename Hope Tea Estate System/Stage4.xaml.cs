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
    /// Interaction logic for Stage4.xaml
    /// </summary>
    public partial class Stage4 : Window
    {
        public Stage4()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Stages s = new Stages();
            s.Show();
            this.Hide();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Level4cs lvl1 = new Level4cs();

            double Input = Convert.ToDouble(txtIW.Text);
            string catagory = ((ComboBoxItem)cmbTC.SelectedItem).Content.ToString();
            double proweight = Convert.ToDouble(txtPW.Text);

            int result = lvl1.insert(Input,catagory,proweight);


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
