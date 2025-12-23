using System;
using System.Windows.Forms;
using checkincheckout;

namespace Apartmentvisitorlog
{
    public partial class Form4 : Form
    {
        private DeliveryDetails deliveryDetails;

        public Form4(DeliveryDetails details = null)
        {
            InitializeComponent();
            deliveryDetails = details ?? new DeliveryDetails();
            this.WindowState = FormWindowState.Maximized;

            LoadMaintenanceDetails();

            // Hook up button events
            button1.Click += button1_Click; // Save
            button2.Click += button2_Click; // Next
            button3.Click += button3_Click; // Back
        }

        private void LoadMaintenanceDetails()
        {
            textBox1.Text = deliveryDetails.CompanyName ?? string.Empty;
            textBox2.Text = deliveryDetails.MaintenanceType ?? string.Empty;
            textBox3.Text = deliveryDetails.VehicleDetails ?? string.Empty;
        }

        private void SaveMaintenanceDetails()
        {
            deliveryDetails.CompanyName = textBox1.Text.Trim();
            deliveryDetails.MaintenanceType = textBox2.Text.Trim();
            deliveryDetails.VehicleDetails = textBox3.Text.Trim();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveMaintenanceDetails();
            MessageBox.Show("Maintenance details saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveMaintenanceDetails();

            // Open Form5 and pass the updated deliveryDetails
            Form5 form5 = new Form5(deliveryDetails);
            form5.WindowState = FormWindowState.Maximized;
            form5.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveMaintenanceDetails();

            // Navigate back to Form2
            Form2 form2 = new Form2(deliveryDetails);
            form2.WindowState = FormWindowState.Maximized;
            form2.Show();
            this.Hide();
        }
    }
}
