using System;
using System.Drawing;
using System.Windows.Forms;
using Apartmentvisitorlog;

namespace enty
{
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
            this.Resize += (s, e) => CenterButtons(); // Re-center on resize

            // Set bigger button sizes here (you can tweak width/height as you like)
            int buttonWidth = 300;
            int buttonHeight = 80;

            button1.Size = new Size(buttonWidth, buttonHeight);
            button2.Size = new Size(buttonWidth, buttonHeight);
            button3.Size = new Size(buttonWidth, buttonHeight);
            button4.Size = new Size(buttonWidth, buttonHeight);
        }

        private void main_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized; // Fullscreen on load
            CenterButtons(); // Center buttons initially
        }

        private void CenterButtons()
        {
            // Common X (horizontal center)
            int centerX = (this.ClientSize.Width - button1.Width) / 2;

            // Calculate starting Y to center the group of 4 buttons
            int buttonHeight = button1.Height;
            int spacing = 30;
            int totalHeight = (buttonHeight * 4) + (spacing * 3);
            int startY = (this.ClientSize.Height - totalHeight) / 2;

            // Set positions
            button1.Location = new Point(centerX, startY);
            button2.Location = new Point(centerX, startY + buttonHeight + spacing);
            button3.Location = new Point(centerX, startY + (buttonHeight + spacing) * 2);
            button4.Location = new Point(centerX, startY + (buttonHeight + spacing) * 3);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Open Form1 (New Visitor)
            Form1 form1 = new Form1();
            form1.Show();
            // this.Hide(); // Optional: hide main menu
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Check if there are any saved visitor records before opening Form2
            if (DataStore.DeliveryRecords.Count > 0)
            {
                // Open Form2 (Already Registered Visitor)
                // Passing empty or first record, you can customize as needed
                DeliveryDetails details = DataStore.DeliveryRecords[0];
                Form2 form2 = new Form2(details);
                form2.Show();
                // this.Hide(); // Optional: hide main menu
            }
            else
            {
                MessageBox.Show("No registered visitor records found. Please register first.",
                                "No Records Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Open Login Form (main2)
            main2 main2 = new main2();
            main2.Show();
            // this.Hide(); // Optional: hide main menu
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Exit the application
            Application.Exit();
        }
    }
}
