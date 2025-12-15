using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hope_Tea_Estate_System
{
    public partial class ManagerPage : Form
    {
        public ManagerPage()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ManagerAccount ma = new ManagerAccount();
            ma.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Stock sm = new Stock();
            sm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Report r = new Report();
            r.Show();
            this.Hide();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            MainWindow mm = new MainWindow();
            mm.Show();
            this.Close();

        }
    }
}
