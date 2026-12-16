namespace SchoolClinicSystem.Forms
{
    partial class MainForm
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
            panelSidebar = new Panel();
            btnLogout = new Button();
            btnManageMedicines = new Button();
            btnDailyReport = new Button();
            btnSearch = new Button();
            btnAddPatient = new Button();
            lblSystemName = new Label();
            panelHeader = new Panel();
            lblWelcome = new Label();
            panelContent = new Panel();
            panelStats = new Panel();
            lblTodayLabel = new Label();
            lblTodayCount = new Label();
            lblRecentTitle = new Label();
            dgvRecent = new DataGridView();
            btnRefresh = new Button();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            panelStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(0, 102, 153);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnManageMedicines);
            panelSidebar.Controls.Add(btnDailyReport);
            panelSidebar.Controls.Add(btnSearch);
            panelSidebar.Controls.Add(btnAddPatient);
            panelSidebar.Controls.Add(lblSystemName);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(240, 700);
            panelSidebar.TabIndex = 0;
            // 
            // lblSystemName
            // 
            lblSystemName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSystemName.ForeColor = Color.White;
            lblSystemName.Location = new Point(15, 30);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(210, 55);
            lblSystemName.TabIndex = 0;
            lblSystemName.Text = "School Clinic\r\nPatient Record System";
            lblSystemName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.FromArgb(0, 122, 204);
            btnAddPatient.FlatAppearance.BorderSize = 0;
            btnAddPatient.FlatStyle = FlatStyle.Flat;
            btnAddPatient.Font = new Font("Segoe UI", 11F);
            btnAddPatient.ForeColor = Color.White;
            btnAddPatient.Location = new Point(20, 120);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(200, 48);
            btnAddPatient.TabIndex = 1;
            btnAddPatient.Text = "  +  Add New Patient";
            btnAddPatient.TextAlign = ContentAlignment.MiddleLeft;
            btnAddPatient.UseVisualStyleBackColor = false;
            btnAddPatient.Click += btnAddPatient_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 122, 204);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 11F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(20, 185);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(200, 48);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "  🔍  Search Records";
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDailyReport
            // 
            btnDailyReport.BackColor = Color.FromArgb(0, 122, 204);
            btnDailyReport.FlatAppearance.BorderSize = 0;
            btnDailyReport.FlatStyle = FlatStyle.Flat;
            btnDailyReport.Font = new Font("Segoe UI", 11F);
            btnDailyReport.ForeColor = Color.White;
            btnDailyReport.Location = new Point(20, 250);
            btnDailyReport.Name = "btnDailyReport";
            btnDailyReport.Size = new Size(200, 48);
            btnDailyReport.TabIndex = 3;
            btnDailyReport.Text = "  📋  Daily Report";
            btnDailyReport.TextAlign = ContentAlignment.MiddleLeft;
            btnDailyReport.UseVisualStyleBackColor = false;
            btnDailyReport.Click += btnDailyReport_Click;
            // 
            // btnManageMedicines
            // 
            btnManageMedicines.BackColor = Color.FromArgb(0, 122, 204);
            btnManageMedicines.FlatAppearance.BorderSize = 0;
            btnManageMedicines.FlatStyle = FlatStyle.Flat;
            btnManageMedicines.Font = new Font("Segoe UI", 11F);
            btnManageMedicines.ForeColor = Color.White;
            btnManageMedicines.Location = new Point(20, 315);
            btnManageMedicines.Name = "btnManageMedicines";
            btnManageMedicines.Size = new Size(200, 48);
            btnManageMedicines.TabIndex = 4;
            btnManageMedicines.Text = "  💊  Manage Medicines";
            btnManageMedicines.TextAlign = ContentAlignment.MiddleLeft;
            btnManageMedicines.UseVisualStyleBackColor = false;
            btnManageMedicines.Click += btnManageMedicines_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(20, 620);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 48);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleCenter;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(240, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 70);
            panelHeader.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(0, 102, 153);
            lblWelcome.Location = new Point(30, 18);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(600, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome,";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(245, 247, 250);
            panelContent.Controls.Add(dgvRecent);
            panelContent.Controls.Add(lblRecentTitle);
            panelContent.Controls.Add(panelStats);
            panelContent.Controls.Add(btnRefresh);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(240, 70);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(30);
            panelContent.Size = new Size(1000, 630);
            panelContent.TabIndex = 2;
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(lblTodayCount);
            panelStats.Controls.Add(lblTodayLabel);
            panelStats.Location = new Point(30, 30);
            panelStats.Name = "panelStats";
            panelStats.Size = new Size(240, 120);
            panelStats.TabIndex = 0;
            // 
            // lblTodayLabel
            // 
            lblTodayLabel.Font = new Font("Segoe UI", 10F);
            lblTodayLabel.ForeColor = Color.Gray;
            lblTodayLabel.Location = new Point(20, 20);
            lblTodayLabel.Name = "lblTodayLabel";
            lblTodayLabel.Size = new Size(200, 25);
            lblTodayLabel.TabIndex = 0;
            lblTodayLabel.Text = "Patients Today";
            // 
            // lblTodayCount
            // 
            lblTodayCount.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTodayCount.ForeColor = Color.FromArgb(0, 102, 153);
            lblTodayCount.Location = new Point(20, 50);
            lblTodayCount.Name = "lblTodayCount";
            lblTodayCount.Size = new Size(200, 55);
            lblTodayCount.TabIndex = 1;
            lblTodayCount.Text = "0";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(0, 102, 153);
            lblRecentTitle.Location = new Point(30, 170);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(400, 30);
            lblRecentTitle.TabIndex = 1;
            lblRecentTitle.Text = "Recent Patient Records";
            // 
            // dgvRecent
            // 
            dgvRecent.AllowUserToAddRows = false;
            dgvRecent.AllowUserToDeleteRows = false;
            dgvRecent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecent.BackgroundColor = Color.White;
            dgvRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecent.Location = new Point(30, 210);
            dgvRecent.MultiSelect = false;
            dgvRecent.Name = "dgvRecent";
            dgvRecent.ReadOnly = true;
            dgvRecent.RowHeadersVisible = false;
            dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecent.Size = new Size(940, 380);
            dgvRecent.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(850, 30);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 700);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "MainForm";
            Text = "Main Form";
            panelSidebar.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Label lblSystemName;
        private Button btnAddPatient;
        private Button btnSearch;
        private Button btnDailyReport;
        private Button btnManageMedicines;
        private Button btnLogout;
        private Panel panelHeader;
        private Label lblWelcome;
        private Panel panelContent;
        private Panel panelStats;
        private Label lblTodayLabel;
        private Label lblTodayCount;
        private Label lblRecentTitle;
        private DataGridView dgvRecent;
        private Button btnRefresh;
    }
}