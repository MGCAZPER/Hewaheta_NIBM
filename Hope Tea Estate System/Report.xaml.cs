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
    /// Interaction logic for Report.xaml
    /// </summary>
    public partial class Report : Window
    {

        public Report()
        {
            InitializeComponent();
            LOADLATESTREPORT();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            {
                ManagerPage mp = new ManagerPage();
                mp.Show();
                this.Hide();
            }

           
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
