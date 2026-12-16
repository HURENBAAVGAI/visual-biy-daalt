using System;
using System.Drawing;
using System.Windows.Forms;

namespace mashinturees
{
    public partial class automashin_nemelt_uilchilgee : UserControl
    {
        public string CarName { get; private set; } = string.Empty;
        public int DailyPrice { get; private set; }
        public int RentalDays { get; private set; }
        public int TotalPrice { get; private set; }
        private readonly Label _labelCarName = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 128, 0),
        };

        public automashin_nemelt_uilchilgee()
        {
            InitializeComponent();

            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;

            _labelCarName.Location = new Point(pictureBox9.Left, pictureBox9.Bottom + 8);
            panel1.Controls.Add(_labelCarName);
        }

        public automashin_nemelt_uilchilgee(string carName, int dailyPrice, int rentalDays, int totalPrice)
        {
            InitializeComponent();

            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;

            _labelCarName.Location = new Point(pictureBox9.Left, pictureBox9.Bottom + 8);
            panel1.Controls.Add(_labelCarName);

            SetCar(carName, dailyPrice, rentalDays, totalPrice);
        }

        public void SetCar(string carName, int dailyPrice, int rentalDays, int totalPrice)
        {
            CarName = carName ?? string.Empty;
            DailyPrice = dailyPrice;
            RentalDays = rentalDays;
            TotalPrice = totalPrice;

            _labelCarName.Text = CarName;

            label4.Text = $"{dailyPrice:N0}₮";
            label5.Text = $"{rentalDays} өдөр";
            label6.Text = $"Нийт: {totalPrice:N0}₮";

            ApplyCarImage(CarName);
        }

        private void ApplyCarImage(string? carName)
        {
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.Image = ResolveCarImage(carName);
        }

        private static Image? ResolveCarImage(string? carName)
        {
            if (string.IsNullOrWhiteSpace(carName))
            {
                return null;
            }

            string name = carName.ToLowerInvariant();

            if (name.Contains("poer") || name.Contains("great wall"))
            {
                return Properties.Resources.poer_taniltsuulga;
            }

            if (name.Contains("570") || name.Contains("lexus"))
            {
                return Properties.Resources._570_taniltsuuglga;
            }

            if (name.Contains("200") || name.Contains("land"))
            {
                return Properties.Resources._200_taniltsuulga;
            }

            return null;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox5_Click(object sender, EventArgs e)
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

        private void pictureBox26_Click(object sender, EventArgs e)
        {

            uilchilgee uil = new uilchilgee();
            uil.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uil);
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {

            uramshuulal uram = new uramshuulal();
            uram.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(uram);
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {

            medeelel medee = new medeelel();
            medee.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(medee);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            customer cust = new customer(CarName, DailyPrice, RentalDays, TotalPrice);
            cust.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(cust);
        }
        

        private void button2_Click(object sender, EventArgs e)
        {

            Автомашин_сонгох auto = new Автомашин_сонгох();
            auto.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(auto);
        }
    }
}