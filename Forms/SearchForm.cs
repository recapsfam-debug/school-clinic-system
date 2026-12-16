using SchoolClinicSystem.Data;
using SchoolClinicSystem.Models;

namespace SchoolClinicSystem.Forms
{
    public partial class SearchForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private List<Patient> _currentList = new List<Patient>();

        public SearchForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Search Patient Records";
            LoadAllRecords();
        }

        private void LoadAllRecords()
        {
            _currentList = _db.GetAllPatients();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = _currentList;

            // Hide the Id column if it exists
            if (dgvPatients.Columns["Id"] != null)
                dgvPatients.Columns["Id"].Visible = false;

            // Make columns nicer
            if (dgvPatients.Columns["PatientName"] != null)
                dgvPatients.Columns["PatientName"].HeaderText = "Patient Name";
            if (dgvPatients.Columns["CourseOrPosition"] != null)
                dgvPatients.Columns["CourseOrPosition"].HeaderText = "Course / Position";
            if (dgvPatients.Columns["VisitDate"] != null)
                dgvPatients.Columns["VisitDate"].HeaderText = "Visit Date";
            if (dgvPatients.Columns["VisitTime"] != null)
                dgvPatients.Columns["VisitTime"].HeaderText = "Time";
            if (dgvPatients.Columns["ChiefComplaint"] != null)
                dgvPatients.Columns["ChiefComplaint"].HeaderText = "Chief Complaint";
            if (dgvPatients.Columns["MedicineOrTreatment"] != null)
                dgvPatients.Columns["MedicineOrTreatment"].HeaderText = "Medicine / Treatment";
            if (dgvPatients.Columns["AttendedBy"] != null)
                dgvPatients.Columns["AttendedBy"].HeaderText = "Attended By";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadAllRecords();
            }
            else
            {
                _currentList = _db.SearchPatients(keyword);
                RefreshGrid();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllRecords();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = dgvPatients.CurrentRow.DataBoundItem as Patient;
            if (selected != null)
            {
                using var form = new PatientForm(selected);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAllRecords(); // refresh after edit
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = dgvPatients.CurrentRow.DataBoundItem as Patient;
            if (selected != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete the record of {selected.PatientName}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _db.DeletePatient(selected.Id);
                    LoadAllRecords();
                    MessageBox.Show("Record deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
            }
        }
    }
}