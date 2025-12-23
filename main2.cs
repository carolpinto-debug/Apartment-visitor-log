using System;
using System.Drawing;
using System.Windows.Forms;
using checkincheckout;

namespace enty
{
    // Session flag to prevent multiple admin logins
    public static class AdminSession
    {
        public static bool IsLoggedIn = false;
    }

    public partial class main2 : Form
    {
        // Hardcoded admin credentials (can later move to config or database)
        private const string AdminEmail = "admin123@gmail.com";
        private const string AdminPassword = "secure123";

        public main2()
        {
            InitializeComponent();
            this.Load += main2_Load;
        }

        private void main2_Load(object sender, EventArgs e)
        {
            // Apply large fonts for better UI
            Font largeFont = new Font("Segoe UI", 16F, FontStyle.Regular);
            Font buttonFont = new Font("Segoe UI", 14F, FontStyle.Bold);

            lblEmail.Font = largeFont;
            txtEmail.Font = largeFont;
            lblPassword.Font = largeFont;
            txtPassword.Font = largeFont;

            btnLogin.Font = buttonFont;
            btnLogin.Size = new Size(200, 60);

            if (btnBack != null)
            {
                btnBack.Font = buttonFont;
                btnBack.Size = new Size(200, 60);
            }

            // Center controls
            int groupLeft = lblEmail.Left;
            int groupRight = Math.Max(txtEmail.Right, Math.Max(txtPassword.Right, btnLogin.Right));
            int groupWidth = groupRight - groupLeft;
            int formCenter = this.ClientSize.Width / 2;
            int shiftX = formCenter - (groupLeft + groupWidth / 2);

            lblEmail.Left += shiftX;
            txtEmail.Left += shiftX;
            lblPassword.Left += shiftX;
            txtPassword.Left += shiftX;
            btnLogin.Left += shiftX;
            if (btnBack != null)
            {
                btnBack.Left += shiftX;
            }

            this.WindowState = FormWindowState.Maximized;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string enteredEmail = txtEmail.Text.Trim();
            string enteredPassword = txtPassword.Text;

            // Prevent duplicate login
            if (AdminSession.IsLoggedIn)
            {
                MessageBox.Show("Admin is already logged in.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate credentials
            if (enteredEmail == AdminEmail && enteredPassword == AdminPassword)
            {
                AdminSession.IsLoggedIn = true;
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormAdmin adminForm = new FormAdmin();

                // Reset session when admin form is closed
                adminForm.FormClosed += (s, args) =>
                {
                    AdminSession.IsLoggedIn = false;
                    this.Show(); // Optionally bring back login form
                };

                adminForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            main mainForm = new main();
            mainForm.Show();
        }
    }
}
