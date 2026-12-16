using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace mashinturees
{
    public class CarItem
    {
        public string Name { get; init; } = string.Empty;
        public int DailyPrice { get; init; }
        public Image? CarImage { get; init; }
    }

    public partial class Автомашин_сонгох : UserControl
    {
        private sealed class CardView
        {
            public required CarItem Car { get; init; }
            public required Label NameLabel { get; init; }
            public required Label PriceLabel { get; init; }
            public required PictureBox CarPicture { get; init; }
            public required Label TotalLabel { get; init; }
            public required PictureBox[] OrderButtons { get; init; }
        }

        private readonly List<CarItem> _cars;
        private readonly List<CardView> _cardViews;

        public Автомашин_сонгох()
        {
            InitializeComponent();

            _cars = new List<CarItem>
            {
                new CarItem { Name = "Lexus 570 (2011)",           DailyPrice = 350000, CarImage = Properties.Resources._5700 },
                new CarItem { Name = "Toyota LAND 200 (2013)",     DailyPrice = 450000, CarImage = Properties.Resources._570 },
                new CarItem { Name = "Great Wall Motor POER (2022)", DailyPrice = 450000, CarImage = Properties.Resources._6 },
                new CarItem { Name = "Toyota LAND 200 (2014)",     DailyPrice = 350000, CarImage = Properties.Resources._570 },
            };

            _cardViews = new List<CardView>
            {
                new CardView
                {
                    Car = _cars[0],
                    NameLabel = label3, PriceLabel = label4,
                    CarPicture = pictureBox7, TotalLabel = label5,
                    OrderButtons = new[] { pictureBox10, pictureBox9 },
                },
                new CardView
                {
                    Car = _cars[1],
                    NameLabel = label8, PriceLabel = label7,
                    CarPicture = pictureBox12, TotalLabel = label6,
                    OrderButtons = new[] { pictureBox6, pictureBox11 },
                },
                new CardView
                {
                    Car = _cars[2],
                    NameLabel = label11, PriceLabel = label10,
                    CarPicture = pictureBox15, TotalLabel = label9,
                    OrderButtons = new[] { pictureBox13, pictureBox14 },
                },
                new CardView
                {
                    Car = _cars[3],
                    NameLabel = label14, PriceLabel = label13,
                    CarPicture = pictureBox18, TotalLabel = label12,
                    OrderButtons = new[] { pictureBox16, pictureBox17 },
                },
            };

            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;

            BindCards();

            dateRangePickerControl1.SelectionChanged += (_, _) => UpdatePrices();
            UpdatePrices();
        }
        private void BindCards()
        {
            foreach (CardView view in _cardViews)
            {
                view.NameLabel.Text = view.Car.Name;
                view.PriceLabel.Text = $"{view.Car.DailyPrice:N0}₮ / өдөр";

                view.CarPicture.Image = view.Car.CarImage;
                view.CarPicture.SizeMode = PictureBoxSizeMode.Zoom;

                foreach (PictureBox button in view.OrderButtons)
                {
                    button.Tag = view.Car;
                    button.Cursor = Cursors.Hand;
                }
            }
        }
        private void UpdatePrices()
        {
            int days = dateRangePickerControl1.RentalDays;

            label2.Text = $"{days} өдөр";

            foreach (CardView view in _cardViews)
            {
                int totalPrice = days * view.Car.DailyPrice;
                view.TotalLabel.Text = $"Нийт: {totalPrice:N0}₮";
            }
        }

        private void OrderCar(CarItem car)
        {
            int days = dateRangePickerControl1.RentalDays;
            int totalPrice = days * car.DailyPrice;

            var page = new automashin_nemelt_uilchilgee(car.Name, car.DailyPrice, days, totalPrice);
            page.Dock = DockStyle.Fill;

            panel1.Controls.Clear();
            panel1.Controls.Add(page);
            page.BringToFront();
        }

        private void ShowPage(UserControl page)
        {
            page.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(page);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if ((sender as Control)?.Tag is CarItem car)
            {
                OrderCar(car);
            }
        }

        private void dateRangePickerControl1_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {
            ShowPage(new medeelel());
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            ShowPage(new uilchilgee());
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            ShowPage(new uramshuulal());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            (FindForm() as Form1)?.ShowHome();
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }
    }
}
