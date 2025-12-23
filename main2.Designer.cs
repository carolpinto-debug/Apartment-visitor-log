namespace enty
{
    partial class main2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Name = "main2";
            this.Text = "Admin Login";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.main2_Load);

            int formWidth = 1024;
            int inputWidth = 400;
            int labelHeight = 40;
            int spacingY = 60;
            int startY = 100;
            int centerX = (formWidth - inputWidth) / 2;

            // Email Label
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(centerX, startY);
            this.lblEmail.Size = new System.Drawing.Size(inputWidth, labelHeight);

            // Email TextBox
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtEmail.Location = new System.Drawing.Point(centerX, startY + spacingY);
            this.txtEmail.Size = new System.Drawing.Size(inputWidth, 40);

            // Password Label
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblPassword.Text = "Password:";
            this.lblPassword.Location = new System.Drawing.Point(centerX, startY + spacingY * 2);
            this.lblPassword.Size = new System.Drawing.Size(inputWidth, labelHeight);

            // Password TextBox
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtPassword.Location = new System.Drawing.Point(centerX, startY + spacingY * 3);
            this.txtPassword.Size = new System.Drawing.Size(inputWidth, 40);
            this.txtPassword.PasswordChar = '*';

            // Buttons
            int buttonWidth = 190;
            int buttonHeight = 50;
            int buttonSpacing = 20;
            int totalButtonWidth = (buttonWidth * 2) + buttonSpacing;
            int buttonStartX = (formWidth - totalButtonWidth) / 2;
            int buttonY = startY + spacingY * 4;

            // Login Button
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(buttonStartX, buttonY);
            this.btnLogin.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.btnLogin.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // Back Button
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnBack.Text = "Back";
            this.btnBack.Location = new System.Drawing.Point(buttonStartX + buttonWidth + buttonSpacing, buttonY);
            this.btnBack.Size = new System.Drawing.Size(buttonWidth, buttonHeight);
            this.btnBack.BackColor = System.Drawing.Color.Gray;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // Add controls to the form
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnBack);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
