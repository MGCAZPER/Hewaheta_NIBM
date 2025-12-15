using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows;

namespace Hope_Tea_Estate_System
{
    public partial class StaffPage : Form
    {
        public StaffPage()
        {
            InitializeComponent();
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            StaffAccounts sf = new StaffAccounts();
            sf.Show();
            this.Hide();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            staffstock sm = new staffstock();
            sm.Show();
            this.Hide();
        }

        private void BtnLog_Click(object sender, EventArgs e)
        {
            Stages sl = new Stages();
            sl.Show();
            this.Hide();
        }
    }
}
