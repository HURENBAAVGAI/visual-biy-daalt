namespace mashinturees
{
    public partial class Form1 : Form
    {
        private readonly Control[] _homeControls;

        private Color _buttonwNormalBackColor;
        private Color _buttonwNormalForeColor;

        private Color _button1NormalBackColor;
        private Color _button1NormalForeColor;

        private Color _button2NormalBackColor;
        private Color _button2NormalForeColor;

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(0, 0);

            _homeControls = panel1.Controls.Cast<Control>().ToArray();

            _buttonwNormalBackColor = buttonw.BackColor;
            _buttonwNormalForeColor = buttonw.ForeColor;

            _button1NormalBackColor = button1.BackColor;
            _button1NormalForeColor = button1.ForeColor;

            _button2NormalBackColor = button2.BackColor;
            _button2NormalForeColor = button2.ForeColor;

            buttonw.FlatStyle = FlatStyle.Flat;
            buttonw.MouseEnter += Buttonw_MouseEnter;
            buttonw.MouseLeave += Buttonw_MouseLeave;

            button1.FlatStyle = FlatStyle.Flat;
            button1.MouseEnter += Button1_MouseEnter;
            button1.MouseLeave += Button1_MouseLeave;

            button2.FlatStyle = FlatStyle.Flat;
            button2.MouseEnter += Button2_MouseEnter;
            button2.MouseLeave += Button2_MouseLeave;

            buttonw.Click += DetailsButton_Click;
            button1.Click += DetailsButton_Click;
            button2.Click += DetailsButton_Click;
        }

        public void ShowHome()
        {
            RemoveCurrentPanelControls(disposeNonHomeControls: true);
            panel1.Controls.AddRange(_homeControls);
            panel1.PerformLayout();
        }

        private void ShowView(Control view)
        {
            view.Dock = DockStyle.Fill;

            RemoveCurrentPanelControls(disposeNonHomeControls: true);
            panel1.Controls.Add(view);
            panel1.PerformLayout();
        }

        private void RemoveCurrentPanelControls(bool disposeNonHomeControls)
        {
            foreach (Control existing in panel1.Controls.Cast<Control>().ToArray())
            {
                panel1.Controls.Remove(existing);

                if (disposeNonHomeControls && !_homeControls.Contains(existing))
                {
                    existing.Dispose();
                }
            }
        }

        private void DetailsButton_Click(object? sender, EventArgs e)
        {
            pictureBox27_Click(sender!, e);
        }

        private void Buttonw_MouseEnter(object? sender, EventArgs e)
        {
            buttonw.BackColor = Color.White;
            buttonw.ForeColor = Color.Purple;
        }

        private void Buttonw_MouseLeave(object? sender, EventArgs e)
        {
            buttonw.BackColor = _buttonwNormalBackColor;
            buttonw.ForeColor = _buttonwNormalForeColor;
        }

        private void Button1_MouseEnter(object? sender, EventArgs e)
        {
            button1.BackColor = Color.White;
            button1.ForeColor = Color.Purple;
        }

        private void Button1_MouseLeave(object? sender, EventArgs e)
        {
            button1.BackColor = _button1NormalBackColor;
            button1.ForeColor = _button1NormalForeColor;
        }

        private void Button2_MouseEnter(object? sender, EventArgs e)
        {
            button2.BackColor = Color.White;
            button2.ForeColor = Color.Purple;
        }

        private void Button2_MouseLeave(object? sender, EventArgs e)
        {
            button2.BackColor = _button2NormalBackColor;
            button2.ForeColor = _button2NormalForeColor;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ShowView(new Автомашин_сонгох());
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            ShowView(new uramshuulal());
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {
            ShowView(new medeelel());
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            ShowView(new uilchilgee());
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            ShowView(new Автомашин_сонгох());
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            ShowView(new uramshuulal());
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            ShowView(new Автомашин_сонгох());
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            ShowView(new uilchilgee());
        }
    }
}