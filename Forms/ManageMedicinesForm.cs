using SchoolClinicSystem.Data;

namespace SchoolClinicSystem.Forms
{
    public partial class ManageMedicinesForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public ManageMedicinesForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Manage Medicines / Stocks";
            LoadMedicines();
        }

        private void LoadMedicines()
        {
            dgvMedicines.DataSource = null;
            var list = _db.GetAllMedicines()
                          .Select(m => new { Medicine = m.Name, Stock = m.Stock })
                          .ToList();

            dgvMedicines.DataSource = list;
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null)
            {
                MessageBox.Show("Please select a medicine first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string medName = dgvMedicines.CurrentRow.Cells["Medicine"].Value.ToString()!;
            int quantity = (int)numQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _db.AddStock(medName, quantity);
            MessageBox.Show($"Added {quantity} stock(s) to {medName}.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadMedicines();
            numQuantity.Value = 10;
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            string name = txtNewMedicine.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a medicine name.", "Missing",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stock = (int)numNewStock.Value;
            _db.AddNewMedicine(name, stock);

            MessageBox.Show($"{name} has been added with {stock} stocks.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtNewMedicine.Clear();
            numNewStock.Value = 50;
            LoadMedicines();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}