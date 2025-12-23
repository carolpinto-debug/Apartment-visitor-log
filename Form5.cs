using System;
using System.Drawing;
using System.Windows.Forms;
using Apartmentvisitorlog;  // Ensure this matches your DeliveryDetails namespace

namespace checkincheckout
{
    public partial class Form5 : Form
    {
        private Button buttonExit;
        private DeliveryDetails deliveryDetails;

        public Form5(DeliveryDetails details = null)
        {
            InitializeComponent();

            deliveryDetails = details ?? new DeliveryDetails();

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            // Create Exit button
            buttonExit = new Button();
            this.Controls.Add(buttonExit);

            // Form events
            this.Load += Form5_Load;
            this.Resize += Form5_Resize;
            this.KeyPreview = true;
            this.KeyDown += Form5_KeyDown;

            // Setup Exit button
            buttonExit.BackColor = Color.Gray;
            buttonExit.ForeColor = Color.White;
            buttonExit.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            buttonExit.Size = new Size(200, 80);
            buttonExit.Text = "Exit";
            buttonExit.Click += ButtonExit_Click;

            // Hook up Check-In and Check-Out buttons
            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            StyleAndPositionButtons();
        }

        private void Form5_Resize(object sender, EventArgs e)
        {
            StyleAndPositionButtons();
        }

        private void StyleAndPositionButtons()
        {
            // Style Check-In button
            button1.BackColor = Color.MediumSeaGreen;
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            button1.Size = new Size(200, 80);

            // Style Check-Out button
            button2.BackColor = Color.Crimson;
            button2.ForeColor = Color.White;
            button2.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            button2.Size = new Size(200, 80);

            // Arrange buttons side by side
            int spacing = 40;
            int totalWidth = button1.Width + button2.Width + spacing;
            int centerX = (this.ClientSize.Width - totalWidth) / 2;
            int centerY = (this.ClientSize.Height - button1.Height) / 2;

            button1.Location = new Point(centerX, centerY);
            button2.Location = new Point(centerX + button1.Width + spacing, centerY);

            // Exit button below
            buttonExit.Location = new Point(
                (this.ClientSize.Width - buttonExit.Width) / 2,
                centerY + button1.Height + 40
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            deliveryDetails.ActionType = "Check In";
            deliveryDetails.ActionTimestamp = DateTime.Now;
            deliveryDetails.ActionType = "Check-In";  // or "Check-Out"
            deliveryDetails.ActionTimestamp = DateTime.Now;


            Form6 form6 = new Form6(deliveryDetails);
            form6.Show();
            // this.Hide(); // optional
        }

        private void button2_Click(object sender, EventArgs e)
        {
            deliveryDetails.ActionType = "Check Out";
            deliveryDetails.ActionTimestamp = DateTime.Now;
            deliveryDetails.ActionType = "Check-Out";  // or "Check-Out"
            deliveryDetails.ActionTimestamp = DateTime.Now;


            Form6 form6 = new Form6(deliveryDetails);
            form6.Show();
            // this.Hide(); // optional
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
