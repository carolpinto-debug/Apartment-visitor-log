using Apartmentvisitorlog;
using System;
using System.Windows.Forms;

namespace Apartmentvisitorlog
{
    public partial class Form1 : Form
    {
        private DeliveryDetails deliveryDetails;

        public Form1(DeliveryDetails details = null)
        {
            InitializeComponent();
            deliveryDetails = details ?? new DeliveryDetails();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Restrict phone number input
            txtPhone.MaxLength = 10;
            txtPhone.KeyPress += TxtPhone_KeyPress;
            txtPhone.TextChanged += TxtPhone_TextChanged;

            // Load any existing values into controls
            LoadForm1Details();
        }

        private void LoadForm1Details()
        {
            txtName.Text = deliveryDetails.Name;
            txtPhone.Text = deliveryDetails.Phone;
            txtEmail.Text = deliveryDetails.Email;
            txtPassword.Text = deliveryDetails.Password;
        }

        private void SaveForm1Details()
        {
            deliveryDetails.Name = txtName.Text.Trim();
            deliveryDetails.Phone = txtPhone.Text.Trim();
            deliveryDetails.Email = txtEmail.Text.Trim();
            deliveryDetails.Password = txtPassword.Text.Trim();
        }

        private void TxtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtPhone_TextChanged(object sender, EventArgs e)
        {
            if (txtPhone.Text.Length > 10)
            {
                int cursorPosition = txtPhone.SelectionStart;
                txtPhone.Text = txtPhone.Text.Substring(0, 10);
                txtPhone.SelectionStart = Math.Min(cursorPosition, 10);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveForm1Details();

            if (string.IsNullOrEmpty(deliveryDetails.Name) ||
                string.IsNullOrEmpty(deliveryDetails.Phone) ||
                string.IsNullOrEmpty(deliveryDetails.Email) ||
                string.IsNullOrEmpty(deliveryDetails.Password))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Saved Details:\nName: {deliveryDetails.Name}\nPhone: {deliveryDetails.Phone}\nEmail: {deliveryDetails.Email}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Next_Click(object sender, EventArgs e)
        {
            SaveForm1Details();

            // Pass the same DeliveryDetails instance to Form2
            Form2 form2 = new Form2(deliveryDetails);
            form2.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
