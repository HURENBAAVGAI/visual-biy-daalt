using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace mashinturees
{
    // Date-range picker extracted from uilchilgee: that class was used both as
    // this small embedded picker and as a full navigation page, but its
    // constructor never called InitializeComponent(), so the page rendered
    // blank (panel1/pictureBoxes were never created) and offered no way back.
    public class DateRangePickerControl : UserControl
    {
        private readonly Label _lblRangeDisplay;
        private readonly Panel _popupPanel;
        private readonly MonthCalendar _calendar;
        private decimal _dailyRate = 120000m;

        // Runtime-only state: keep the WinForms designer from trying to
        // serialize these (private setters / computed values).
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime StartDate { get; private set; } = DateTime.Today;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime EndDate { get; private set; } = DateTime.Today;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public decimal DailyRate
        {
            get => _dailyRate;
            set
            {
                _dailyRate = value < 0 ? 0 : value;
                UpdateDisplay();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int RentalDays => Math.Max(1, (EndDate.Date - StartDate.Date).Days + 1);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalPrice => RentalDays * _dailyRate;

        public event EventHandler? SelectionChanged;

        public DateRangePickerControl()
        {
            Size = new Size(360, 38);

            _lblRangeDisplay = new Label
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 40, 40),
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _lblRangeDisplay.Click += ToggleCalendar;

            _calendar = new MonthCalendar
            {
                CalendarDimensions = new Size(2, 1),
                MinDate = DateTime.Today,
                MaxSelectionCount = 60,
                ShowToday = false,
                ShowTodayCircle = false,
                Location = new Point(4, 4)
            };
            _calendar.DateSelected += Calendar_DateSelected;

            _popupPanel = new Panel
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Visible = false,
                AutoSize = true,
                Padding = new Padding(4)
            };
            _popupPanel.Controls.Add(_calendar);

            Controls.Add(_lblRangeDisplay);
            UpdateDisplay();
        }

        private void ToggleCalendar(object? sender, EventArgs e)
        {
            if (Parent == null) return;

            if (!_popupPanel.Visible)
            {
                _popupPanel.Location = new Point(this.Left, this.Bottom + 2);
                if (!Parent.Controls.Contains(_popupPanel))
                {
                    Parent.Controls.Add(_popupPanel);
                }
                _popupPanel.BringToFront();
                _popupPanel.Visible = true;
            }
            else
            {
                _popupPanel.Visible = false;
            }
        }

        private void Calendar_DateSelected(object? sender, DateRangeEventArgs e)
        {
            StartDate = e.Start.Date;
            EndDate = e.End.Date;

            UpdateDisplay();
            SelectionChanged?.Invoke(this, EventArgs.Empty);

            if (e.End > e.Start)
            {
                _popupPanel.Visible = false;
            }
        }

        private void UpdateDisplay()
        {
            _lblRangeDisplay.Text = $"{StartDate:yyyy/MM/dd} ~ {EndDate:yyyy/MM/dd} ({RentalDays} хоног)";
        }
    }
}
