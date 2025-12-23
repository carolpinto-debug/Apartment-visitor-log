using System;
using System.Windows.Forms;

namespace Apartmentvisitorlog
{
    public partial class Form3 : Form
    {
        private DeliveryDetails deliveryDetails;

        public Form3(DeliveryDetails details = null)
        {
            InitializeComponent();
            deliveryDetails = details ?? new DeliveryDetails();
            this.WindowState = FormWindowState.Maximized;

            // Load previously saved delivery details into the fields
            LoadDeliveryDetails();

            // Hook up button events
            button1.Click += Button1_Click; // Save
            button2.Click += Button2_Click; // Next
            button3.Click += Button3_Click; // Back
        }

        private void LoadDeliveryDetails()
        {
            textBox1.Text = deliveryDetails.CompanyName;
            textBox2.Text = deliveryDetails.DeliveryType;
            textBox3.Text = deliveryDetails.VehicleDetails;
        }

        private void SaveDeliveryDetails()
        {
            deliveryDetails.CompanyName = textBox1.Text.Trim();
            deliveryDetails.DeliveryType = textBox2.Text.Trim();
            deliveryDetails.VehicleDetails = textBox3.Text.Trim();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            SaveDeliveryDetails();

            MessageBox.Show("Details Saved:\n" +
                            $"Company Name: {deliveryDetails.CompanyName}\n" +
                            $"Delivery Type: {deliveryDetails.DeliveryType}\n" +
                            $"Vehicle Details: {deliveryDetails.VehicleDetails}",
                            "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            // Navigate back to Form2 with data
            Form2 form2 = new Form2(deliveryDetails);
            form2.WindowState = FormWindowState.Maximized;
            form2.Show();
            this.Hide();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            SaveDeliveryDetails();

            // Go to Form5, pass delivery details to preserve user inputs
            checkincheckout.Form5 form5 = new checkincheckout.Form5(deliveryDetails);
            form5.WindowState = FormWindowState.Maximized;
            form5.Show();
            this.Hide();
        }
    }
}
