using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace mashinturees
{
    public partial class customer : UserControl
    {
        SqlConnection con;
        SqlCommand cmd;
        string QueryStr;
        string connStr = @"Server=localhost\SQLEXPRESS;Database=auto;Trusted_Connection=True;";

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

        public customer()
        {
            InitializeComponent();

            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            _labelCarName.Location = new Point(pictureBox9.Left, pictureBox9.Bottom + 8);
            panel1.Controls.Add(_labelCarName);
        }

        public customer(string carName, int dailyPrice, int rentalDays, int totalPrice)
        {
            InitializeComponent();

            DailyPrice = dailyPrice;
            RentalDays = rentalDays;
            TotalPrice = totalPrice;

            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            _labelCarName.Location = new Point(pictureBox9.Left, pictureBox9.Bottom + 8);
            panel1.Controls.Add(_labelCarName);

            SetCar(carName);
        }

        public void SetCar(string carName)
        {
            CarName = carName ?? string.Empty;
            _labelCarName.Text = CarName;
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
                return null;

            string name = carName.ToLowerInvariant();

            if (name.Contains("poer") || name.Contains("great wall"))
                return Properties.Resources.poer_taniltsuulga;

            if (name.Contains("570") || name.Contains("lexus"))
                return Properties.Resources._570_taniltsuuglga;

            if (name.Contains("200") || name.Contains("land"))
                return Properties.Resources._200_taniltsuulga;

            return null;
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }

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

        private void button2_Click(object sender, EventArgs e)
        {
            Автомашин_сонгох auto = new Автомашин_сонгох();
            auto.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(auto);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con = new SqlConnection(connStr);
            con.Open();

            QueryStr = @"INSERT INTO customers (ner, ovog, utas, gmail, joloonii_unemleh, registr)
                 VALUES (@ner, @ovog, @utas, @gmail, @joloonii_unemleh, @registr);
                 SELECT SCOPE_IDENTITY();";

            cmd = new SqlCommand(QueryStr, con);
            cmd.Parameters.AddWithValue("@ner", textBox1.Text.Trim());
            cmd.Parameters.AddWithValue("@ovog", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@utas", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@gmail", textBox4.Text.Trim());
            cmd.Parameters.AddWithValue("@joloonii_unemleh", textBox6.Text.Trim());
            cmd.Parameters.AddWithValue("@registr", textBox7.Text.Trim());

            int newCustomerId = Convert.ToInt32(cmd.ExecuteScalar());

            QueryStr = @"INSERT INTO rentals (customer_id, car_name, daily_price, rental_days, total_price)
                 VALUES (@customer_id, @car_name, @daily_price, @rental_days, @total_price)";

            cmd = new SqlCommand(QueryStr, con);
            cmd.Parameters.AddWithValue("@customer_id", newCustomerId);
            cmd.Parameters.AddWithValue("@car_name", CarName);
            cmd.Parameters.AddWithValue("@daily_price", DailyPrice);
            cmd.Parameters.AddWithValue("@rental_days", RentalDays);
            cmd.Parameters.AddWithValue("@total_price", TotalPrice);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Амжилттай баталгаажлаа", "Мэдэгдэл", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }
    }
}
