using System;
using System.Drawing;
using System.Windows.Forms;
using Apartmentvisitorlog;
using enty; 

namespace checkincheckout
{
    public partial class Form6 : Form
    {
        private DeliveryDetails deliveryDetails;

        public Form6(DeliveryDetails details)
        {
            InitializeComponent();
            deliveryDetails = details ?? new DeliveryDetails();

            this.WindowState = FormWindowState.Maximized;
            this.Load += Form6_Load;
            this.Resize += (s, e) => CenterControls();
            this.button1.Click += button1_Click;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Display formatted ActionDate and ActionTime
            textBox1.Text = deliveryDetails.ActionDate;
            textBox2.Text = deliveryDetails.ActionTime;

            // Format and display action type
            string actionText = string.IsNullOrWhiteSpace(deliveryDetails.ActionType)
                ? "Action Unknown"
                : deliveryDetails.ActionType.Replace("-", " ");

            this.Text = actionText;
            labelActionType.Text = actionText;

            CenterControls();
        }

        private void CenterControls()
        {
            int centerX = (this.ClientSize.Width - Date.Width) / 2;
            int centerY = (this.ClientSize.Height - Date.Height) / 2;

            Date.Location = new Point(centerX, centerY - 40);

            int buttonX = Date.Right - button1.Width;
            int buttonY = Date.Bottom + 20;
            button1.Location = new Point(buttonX, buttonY);

            int labelX = Date.Left + (Date.Width - labelActionType.Width) / 2;
            labelActionType.Location = new Point(labelX, Date.Top - labelActionType.Height - 20);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Add the delivery record
            DataStore.DeliveryRecords.Add(deliveryDetails);

            // Determine message based on action
            string actionMessage = deliveryDetails.ActionType?.ToLower() == "check-in"
                ? "Successfully Checked In"
                : deliveryDetails.ActionType?.ToLower() == "check-out"
                    ? "Successfully Checked Out"
                    : "Action recorded";

            // Hide current form before showing message box
            this.Hide();

            // Show message box first
            DialogResult result = MessageBox.Show(actionMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                main mainForm = new main();
                mainForm.WindowState = FormWindowState.Maximized;
                mainForm.Show();

                // Now close this form to free resources
                this.Close();
        }

    }
}
