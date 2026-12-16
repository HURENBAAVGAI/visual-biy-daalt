using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mashinturees
{
    public partial class medeelel : UserControl
    {
        public medeelel()
        {
            InitializeComponent();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            Автомашин_сонгох auto = new Автомашин_сонгох();
            auto.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(auto);
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            uramshuulal uram = new uramshuulal();
            uram.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uram);
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            uilchilgee uil = new uilchilgee();
            uil.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uil);
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {

        }
    }
}
