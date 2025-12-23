using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Apartmentvisitorlog;

namespace checkincheckout
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
            this.Load += FormAdmin_Load;
            btnDelete.Click += BtnDelete_Click;
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            // Group to avoid duplicate rows for same visitor + action + timestamp
            var displayData = DataStore.DeliveryRecords
                .GroupBy(d => new { d.Name, d.ActionTimestamp, d.ActionType })
                .Select(g => g.First())
                .Select(d => new
                {
                    d.Name,
                    d.Phone,
                    d.Email,
                    d.ApartmentName,
                    d.UnitNumber,
                    d.Purpose,
                    d.CompanyName,
                    d.DeliveryType,
                    d.VehicleDetails,
                    d.MaintenanceType,
                    d.ActionType,
                    d.ActionTimestamp
                })
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = displayData;

            // Large font for readability
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 14F);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            // Auto resize columns, read-only grid, full row selection
            dataGridView1.AutoResizeColumns();
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            this.WindowState = FormWindowState.Maximized;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                string nameToDelete = selectedRow.Cells["Name"].Value.ToString();
                string timestampStr = selectedRow.Cells["ActionTimestamp"].Value.ToString();
                string actionType = selectedRow.Cells["ActionType"].Value.ToString();

                if (DateTime.TryParse(timestampStr, out DateTime timestamp))
                {
                    // Find matching record in actual DataStore by Name + Timestamp + ActionType
                    var toRemove = DataStore.DeliveryRecords
                        .FirstOrDefault(d =>
                            d.Name == nameToDelete &&
                            d.ActionTimestamp == timestamp &&
                            d.ActionType == actionType);

                    if (toRemove != null)
                    {
                        DataStore.DeliveryRecords.Remove(toRemove);
                        MessageBox.Show("Entry deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormAdmin_Load(null, null); // Refresh the grid
                    }
                    else
                    {
                        MessageBox.Show("Selected entry not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid timestamp format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: handle cell clicks if needed
        }
    }
}
