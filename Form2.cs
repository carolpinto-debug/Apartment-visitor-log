using System;
using System.Windows.Forms;
using checkincheckout;

namespace Apartmentvisitorlog
{
    public partial class Form2 : Form
    {
        private DeliveryDetails deliveryDetails;

        public Form2(DeliveryDetails details = null)
        {
            InitializeComponent();
            deliveryDetails = details ?? new DeliveryDetails();
            this.WindowState = FormWindowState.Maximized;

            // Hide the textbox initially
            txtPurpose.Visible = false;
            LoadVisitorDetails();

            comboBoxPurpose.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        private void LoadVisitorDetails()
        {
            txtName1.Text = deliveryDetails.ApartmentName;
            txtNumber.Text = deliveryDetails.UnitNumber;

            // Set the selected item or handle "Other"
            if (!string.IsNullOrEmpty(deliveryDetails.Purpose))
            {
                if (comboBoxPurpose.Items.Contains(deliveryDetails.Purpose))
                {
                    comboBoxPurpose.SelectedItem = deliveryDetails.Purpose;
                }
                else
                {
                    comboBoxPurpose.SelectedItem = "Other (Please Specify)";
                    txtPurpose.Visible = true;
                    txtPurpose.Text = deliveryDetails.Purpose;
                }
            }
        }

        private void SaveVisitorDetails()
        {
            deliveryDetails.ApartmentName = txtName1.Text.Trim();
            deliveryDetails.UnitNumber = txtNumber.Text.Trim();

            string purpose = comboBoxPurpose.SelectedItem?.ToString();
            if (purpose == "Other (Please Specify)")
                purpose = txtPurpose.Text.Trim();

            deliveryDetails.Purpose = purpose;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxPurpose.SelectedItem != null &&
                comboBoxPurpose.SelectedItem.ToString() == "Other (Please Specify)")
            {
                txtPurpose.Visible = true;
            }
            else
            {
                txtPurpose.Visible = false;
                txtPurpose.Text = string.Empty; // Clear custom input if not needed
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveVisitorDetails();

            MessageBox.Show($"Saved:\nApartment: {deliveryDetails.ApartmentName}\nUnit: {deliveryDetails.UnitNumber}\nPurpose: {deliveryDetails.Purpose}");
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            SaveVisitorDetails();

            if (string.IsNullOrEmpty(deliveryDetails.ApartmentName) || string.IsNullOrEmpty(deliveryDetails.UnitNumber))
            {
                MessageBox.Show("Please enter both Apartment Name and Unit Number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxPurpose.SelectedItem == null)
            {
                MessageBox.Show("Please select a purpose from the dropdown.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedPurpose = comboBoxPurpose.SelectedItem.ToString();

            if (selectedPurpose == "Delivery")
            {
                // Pass deliveryDetails to Form3
                Form3 form3 = new Form3(deliveryDetails);
                form3.WindowState = FormWindowState.Maximized;
                form3.Show();
                this.Hide();
            }
            else if (selectedPurpose == "Maintenance")
            {
                // Pass deliveryDetails to Form4
                Form4 form4 = new Form4(deliveryDetails);
                form4.WindowState = FormWindowState.Maximized;
                form4.Show();
                this.Hide();
            }
            else if (selectedPurpose == "Visitor" ||
                     (selectedPurpose == "Other (Please Specify)" && !string.IsNullOrWhiteSpace(txtPurpose.Text)))
            {
                // Pass deliveryDetails to Form5
                Form5 form5 = new Form5(deliveryDetails);
                form5.WindowState = FormWindowState.Maximized;
                form5.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("No next step defined for the selected purpose.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            // Go back to Form1 and pass deliveryDetails
            Form1 form1 = new Form1(deliveryDetails);
            form1.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
