using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mashinturees
{
    public partial class uramshuulal : UserControl
    {
        public uramshuulal()
        {
            InitializeComponent();
        }

        private void pictureBox24_Click_1(object sender, EventArgs e)
        {
            Автомашин_сонгох auto = new Автомашин_сонгох();
            auto.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(auto);
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {
            medeelel medee = new medeelel();
            medee.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(medee);
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            uilchilgee uil = new uilchilgee();
            uil.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uil);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }
    }
}
