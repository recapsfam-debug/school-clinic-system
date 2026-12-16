namespace SchoolClinicSystem.Forms
{
    partial class DailyReportForm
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
            panelTop = new Panel();
            btnToday = new Button();
            btnLoad = new Button();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            lblCount = new Label();
            dgvReport = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblCount);
            panelTop.Controls.Add(btnToday);
            panelTop.Controls.Add(btnLoad);
            panelTop.Controls.Add(dtpDate);
            panelTop.Controls.Add(lblDate);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 70);
            panelTop.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.Location = new Point(20, 25);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(50, 23);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 11F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(75, 22);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 27);
            dtpDate.TabIndex = 1;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(0, 122, 204);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(230, 20);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 32);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load Report";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnToday
            // 
            btnToday.BackColor = Color.FromArgb(40, 167, 69);
            btnToday.FlatAppearance.BorderSize = 0;
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToday.ForeColor = Color.White;
            btnToday.Location = new Point(350, 20);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(100, 32);
            btnToday.TabIndex = 3;
            btnToday.Text = "Today";
            btnToday.UseVisualStyleBackColor = false;
            btnToday.Click += btnToday_Click;
            // 
            // lblCount
            // 
            lblCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(0, 102, 153);
            lblCount.Location = new Point(500, 24);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(250, 25);
            lblCount.TabIndex = 4;
            lblCount.Text = "Total Patients: 0";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(0, 70);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(900, 430);
            dgvReport.TabIndex = 1;
            // 
            // DailyReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(dgvReport);
            Controls.Add(panelTop);
            Name = "DailyReportForm";
            Text = "Daily Report";
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnLoad;
        private Button btnToday;
        private Label lblCount;
        private DataGridView dgvReport;
    }
}
