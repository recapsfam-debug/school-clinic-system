using SchoolClinicSystem.Data;
using SchoolClinicSystem.Models;

namespace SchoolClinicSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            this.Text = "School Clinic Patient Record System";
            this.WindowState = FormWindowState.Maximized;
            lblWelcome.Text = $"Welcome, {_currentUser.FullName}";

            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            var todayPatients = _db.GetPatientsByDate(DateTime.Today);
            lblTodayCount.Text = todayPatients.Count.ToString();

            var allPatients = _db.GetAllPatients();
            var recent = allPatients.Take(10).ToList();

            dgvRecent.DataSource = null;
            dgvRecent.DataSource = recent;

            if (dgvRecent.Columns["Id"] != null)
                dgvRecent.Columns["Id"].Visible = false;
            if (dgvRecent.Columns["PatientName"] != null)
                dgvRecent.Columns["PatientName"].HeaderText = "Patient Name";
            if (dgvRecent.Columns["CourseOrPosition"] != null)
                dgvRecent.Columns["CourseOrPosition"].HeaderText = "Course / Position";
            if (dgvRecent.Columns["VisitDate"] != null)
                dgvRecent.Columns["VisitDate"].HeaderText = "Date";
            if (dgvRecent.Columns["VisitTime"] != null)
                dgvRecent.Columns["VisitTime"].HeaderText = "Time";
            if (dgvRecent.Columns["ChiefComplaint"] != null)
                dgvRecent.Columns["ChiefComplaint"].HeaderText = "Chief Complaint";
            if (dgvRecent.Columns["AttendedBy"] != null)
                dgvRecent.Columns["AttendedBy"].HeaderText = "Attended By";

            if (dgvRecent.Columns["Age"] != null) dgvRecent.Columns["Age"].Visible = false;
            if (dgvRecent.Columns["MedicineOrTreatment"] != null) dgvRecent.Columns["MedicineOrTreatment"].Visible = false;
            if (dgvRecent.Columns["Remarks"] != null) dgvRecent.Columns["Remarks"].Visible = false;
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            using var form = new PatientForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadDashboardData();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using var form = new SearchForm();
            form.ShowDialog();
            LoadDashboardData();
        }

        private void btnDailyReport_Click(object sender, EventArgs e)
        {
            using var form = new DailyReportForm();
            form.ShowDialog();
        }

        private void btnManageMedicines_Click(object sender, EventArgs e)
        {
            using var form = new ManageMedicinesForm();
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.FormClosed += (s, args) => this.Close();
                login.Show();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
    }
}