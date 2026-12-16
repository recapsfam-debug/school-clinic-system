using SchoolClinicSystem.Data;
using SchoolClinicSystem.Models;

namespace SchoolClinicSystem.Forms
{
    public partial class DailyReportForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public DailyReportForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Daily Patient Report";
            dtpDate.Value = DateTime.Today;
            LoadReport();
        }

        private void LoadReport()
        {
            var list = _db.GetPatientsByDate(dtpDate.Value.Date);
            dgvReport.DataSource = null;
            dgvReport.DataSource = list;

            lblCount.Text = $"Total Patients: {list.Count}";

            if (dgvReport.Columns["Id"] != null)
                dgvReport.Columns["Id"].Visible = false;

            if (dgvReport.Columns["PatientName"] != null)
                dgvReport.Columns["PatientName"].HeaderText = "Patient Name";
            if (dgvReport.Columns["CourseOrPosition"] != null)
                dgvReport.Columns["CourseOrPosition"].HeaderText = "Course / Position";
            if (dgvReport.Columns["VisitTime"] != null)
                dgvReport.Columns["VisitTime"].HeaderText = "Time";
            if (dgvReport.Columns["ChiefComplaint"] != null)
                dgvReport.Columns["ChiefComplaint"].HeaderText = "Chief Complaint";
            if (dgvReport.Columns["MedicineOrTreatment"] != null)
                dgvReport.Columns["MedicineOrTreatment"].HeaderText = "Medicine / Treatment";
            if (dgvReport.Columns["AttendedBy"] != null)
                dgvReport.Columns["AttendedBy"].HeaderText = "Attended By";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            LoadReport();
        }
    }
}