using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace drawing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics ad = textBox1.CreateGraphics();
            Pen mypen = new Pen(Color.Red, 5);
            //draw line
            // ad.DrawLine(mypen, 100, 100, 200, 250);

            //draw circle
            //ad.DrawEllipse(mypen, 200, 200, 50, 50);

            //drawing Ellipse
            //ad.DrawEllipse(mypen, 150, 150, 120, 50);

            Colordialog1.showdialog();
            Brush brush = new SolidBrush(Color.Red);
            AllowDrop.fil

            
        }
    }
}
