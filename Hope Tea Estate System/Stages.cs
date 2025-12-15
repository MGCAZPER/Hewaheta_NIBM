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
    public partial class Stages : Form
    {
        public Stages()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Stage1 s1 = new Stage1();
            s1.Show();
            this.Hide();
        }

        private void BtnLog_Click(object sender, EventArgs e)
        {
            Stage2 s2 = new Stage2();
            s2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Stage3 s3 = new Stage3();
            s3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Stage4 s4 = new Stage4();
            s4.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Manufacturing m = new Manufacturing();
            m.Show();
            this.Hide();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            StaffPage sp = new StaffPage();
            sp.Show();
            this.Hide();
        }
    }
}
