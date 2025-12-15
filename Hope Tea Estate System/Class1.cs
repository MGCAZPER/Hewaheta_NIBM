using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hope_Tea_Estate_System
{
    public class Class1
    {
        protected double txtProQ;
        protected double txtMV;
        protected double txtTP;
        protected string txtTOT;
        

        public double proQ
        {
            get { return txtProQ; }
            set { txtProQ = value;}
        }
        public double MV
        {
            get { return txtMV; }
            set { txtMV = value; }
        }
        public string TOt
        {
            get { return txtTOT; }
            set { txtTOT = value; }
        }
        public double Tp
        {
            get { return txtTP; }
        }

        public void CalculateTotal()
        {
            double total = txtProQ * txtMV;
            txtTP = total;
        }
    }

}
