namespace SchoolClinicSystem.Forms
{
    partial class ManageMedicinesForm
    {
        private System.ComponentModel.IContainer components = null;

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
            dgvMedicines = new DataGridView();
            panelBottom = new Panel();
            btnClose = new Button();
            btnAddStock = new Button();
            numQuantity = new NumericUpDown();
            lblQty = new Label();
            panelNew = new Panel();
            btnAddNew = new Button();
            numNewStock = new NumericUpDown();
            lblNewStock = new Label();
            txtNewMedicine = new TextBox();
            lblNew = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNewStock).BeginInit();
            SuspendLayout();
            // 
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.AllowUserToDeleteRows = false;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.BackgroundColor = Color.White;
            dgvMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicines.Dock = DockStyle.Fill;
            dgvMedicines.Location = new Point(0, 0);
            dgvMedicines.MultiSelect = false;
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowHeadersVisible = false;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.Size = new Size(600, 320);
            dgvMedicines.TabIndex = 0;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.White;
            panelBottom.Controls.Add(btnClose);
            panelBottom.Controls.Add(btnAddStock);
            panelBottom.Controls.Add(numQuantity);
            panelBottom.Controls.Add(lblQty);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 400);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(600, 60);
            panelBottom.TabIndex = 1;
            // 
            // lblQty
            // 
            lblQty.Location = new Point(20, 20);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(70, 23);
            lblQty.TabIndex = 0;
            lblQty.Text = "Quantity:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(95, 18);
            numQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(80, 23);
            numQuantity.TabIndex = 1;
            numQuantity.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAddStock
            // 
            btnAddStock.BackColor = Color.FromArgb(0, 122, 204);
            btnAddStock.FlatAppearance.BorderSize = 0;
            btnAddStock.FlatStyle = FlatStyle.Flat;
            btnAddStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddStock.ForeColor = Color.White;
            btnAddStock.Location = new Point(190, 12);
            btnAddStock.Name = "btnAddStock";
            btnAddStock.Size = new Size(120, 35);
            btnAddStock.TabIndex = 2;
            btnAddStock.Text = "Add Stock";
            btnAddStock.UseVisualStyleBackColor = false;
            btnAddStock.Click += btnAddStock_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Gray;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(470, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 35);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panelNew
            // 
            panelNew.BackColor = Color.FromArgb(245, 247, 250);
            panelNew.Controls.Add(btnAddNew);
            panelNew.Controls.Add(numNewStock);
            panelNew.Controls.Add(lblNewStock);
            panelNew.Controls.Add(txtNewMedicine);
            panelNew.Controls.Add(lblNew);
            panelNew.Dock = DockStyle.Bottom;
            panelNew.Location = new Point(0, 320);
            panelNew.Name = "panelNew";
            panelNew.Size = new Size(600, 80);
            panelNew.TabIndex = 2;
            // 
            // lblNew
            // 
            lblNew.Location = new Point(20, 15);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(100, 23);
            lblNew.TabIndex = 0;
            lblNew.Text = "New Medicine:";
            // 
            // txtNewMedicine
            // 
            txtNewMedicine.Location = new Point(125, 12);
            txtNewMedicine.Name = "txtNewMedicine";
            txtNewMedicine.Size = new Size(180, 23);
            txtNewMedicine.TabIndex = 1;
            // 
            // lblNewStock
            // 
            lblNewStock.Location = new Point(320, 15);
            lblNewStock.Name = "lblNewStock";
            lblNewStock.Size = new Size(50, 23);
            lblNewStock.TabIndex = 2;
            lblNewStock.Text = "Stock:";
            // 
            // numNewStock
            // 
            numNewStock.Location = new Point(375, 12);
            numNewStock.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNewStock.Name = "numNewStock";
            numNewStock.Size = new Size(70, 23);
            numNewStock.TabIndex = 3;
            numNewStock.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(40, 167, 69);
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(460, 8);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(120, 32);
            btnAddNew.TabIndex = 4;
            btnAddNew.Text = "Add Medicine";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // ManageMedicinesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 460);
            Controls.Add(dgvMedicines);
            Controls.Add(panelNew);
            Controls.Add(panelBottom);
            Name = "ManageMedicinesForm";
            Text = "Manage Medicines";
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelNew.ResumeLayout(false);
            panelNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNewStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMedicines;
        private Panel panelBottom;
        private Label lblQty;
        private NumericUpDown numQuantity;
        private Button btnAddStock;
        private Button btnClose;
        private Panel panelNew;
        private Label lblNew;
        private TextBox txtNewMedicine;
        private Label lblNewStock;
        private NumericUpDown numNewStock;
        private Button btnAddNew;
    }
}