namespace enty
{
    partial class main
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // button1 - New
            //
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.2F,
           System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(165, 100);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 40);
            this.button1.TabIndex = 0;
            this.button1.Text = "New";
            this.button1.BackColor = System.Drawing.Color.LightBlue;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button2 - Already Registered
            //
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10.2F,
           System.Drawing.FontStyle.Bold);
            this.button2.Location = new System.Drawing.Point(165, 160);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 40);
            this.button2.TabIndex = 1;
            this.button2.Text = "Already Registered";
            this.button2.BackColor = System.Drawing.Color.LightBlue;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // button3 - Admin
            //
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10.2F,
           System.Drawing.FontStyle.Bold);
            this.button3.Location = new System.Drawing.Point(165, 220);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(150, 40);
            this.button3.TabIndex = 2;
            this.button3.Text = "Admin";
            this.button3.BackColor = System.Drawing.Color.LightBlue;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            //
            // button4 - Exit
            //
            this.button4.Font = new System.Drawing.Font("Segoe UI", 10.2F,
           System.Drawing.FontStyle.Bold);
            this.button4.Location = new System.Drawing.Point(165, 280);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(150, 40);
            this.button4.TabIndex = 3;
            this.button4.Text = "Exit";
            this.button4.BackColor = System.Drawing.Color.LightBlue;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            //
            // main
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 400);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Apartment visitor log";
            this.Load += new System.EventHandler(this.main_Load);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized; // Fullscreen
            this.ResumeLayout(false);
        }
        #endregion
    }
}