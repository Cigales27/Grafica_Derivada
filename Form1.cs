using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Derivada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //double x = 8;
            //double deltaX = 0.0001;
            //double y;

            //// y= ( x * x + deltaX) - (x * x) / deltaX
            ////y = (Math.Pow(x + deltaX, 2) - Math.Pow(x, 2)) / deltaX;

            //for ( x = -10 ; x <= 10; x ++)
            //{
            //    y = 2 * Math.Pow(x, 2);
            //    chart1.Series[0].Points.AddXY(x, y);

            //    y = (2 * Math.Pow( x + deltaX, 2) - 2 * Math.Pow(x, 2)) / deltaX;
            //    chart1.Series[1].Points.AddXY(x, y);

            //    y = ( 4 * (x + deltaX) - 4 * x) / deltaX;
            //    chart1.Series[2].Points.AddXY(x, y);
            //}
            Func<double, double> funcion = x => 5 * Math.Pow(x, 4) - 7 * x + 3; double y;
            for (int x = -10; x <= 10; x++)
            {
                y = Derivada(funcion, x, 0.0001);
                chart1.Series[].Points.AddXY(x, y);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Func<double , double> funcion = x=> 2 * Math.Pow(x, 2) + 5 * x - 3;

            Func<double, double> funcion = x => 4 * Math.Pow(x, 3) - 5 * Math.Pow(x , 2) + 3 * x + 5; double y;
            for( int x  = -10 ; x <= 10; x++)
            {
                y = Derivada(funcion, x, 0.0001);
                chart1.Series[1].Points.AddXY(x, y);
            }
        }

        public double Derivada(Func<double, double> f, double x, double deltaX)
        {
            double y = (f(x + deltaX) - f(x)) / deltaX;
            return y;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Func<double, double> funcion = x => 4 * Math.Pow(x, 4) + 2 * Math.Pow(x, 3) - 7 * Math.Pow(x, 2) + 2 * x + 6; double y;
            for (int x = -10; x <= 10; x++)
            {
                y = Derivada(funcion, x, 0.0001);
                chart1.Series[1].Points.AddXY(x, y);
            }
        }
    }
}
