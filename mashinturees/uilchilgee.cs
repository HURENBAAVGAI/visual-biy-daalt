using System;
using System.Drawing;
using System.Windows.Forms;

namespace mashinturees
{
    public partial class uilchilgee : UserControl
    {
        public uilchilgee()
        {
            InitializeComponent();
        }

        private void pictureBox24_Click(object sender, EventArgs e)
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

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            uramshuulal uram = new uramshuulal();
            uram.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uram);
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
