using SchoolClinicSystem.Data;
using SchoolClinicSystem.Models;

namespace SchoolClinicSystem.Forms
{
    public partial class PatientForm : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private Patient? _editingPatient = null;

        public PatientForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Add New Patient Record";

            dtpVisitDate.Value = DateTime.Today;
            txtVisitTime.Text = DateTime.Now.ToString("HH:mm");

            LoadMedicines();
        }

        public PatientForm(Patient patient) : this()
        {
            _editingPatient = patient;
            this.Text = "Edit Patient Record";
            btnSave.Text = "Update Record";

            txtPatientName.Text = patient.PatientName;
            numAge.Value = patient.Age;
            txtCourseOrPosition.Text = patient.CourseOrPosition;
            dtpVisitDate.Value = patient.VisitDate;
            txtVisitTime.Text = patient.VisitTime;
            txtChiefComplaint.Text = patient.ChiefComplaint;
            txtRemarks.Text = patient.Remarks;
            txtAttendedBy.Text = patient.AttendedBy;

            // Select the medicine if it exists
            if (!string.IsNullOrEmpty(patient.MedicineOrTreatment))
            {
                cmbMedicine.SelectedItem = patient.MedicineOrTreatment;
            }
        }

        private void LoadMedicines()
        {
            cmbMedicine.Items.Clear();
            cmbMedicine.Items.Add("None");          // Optional - no medicine

            var medicines = _db.GetAllMedicines();
            foreach (var med in medicines)
            {
                cmbMedicine.Items.Add(med.Name);
            }

            cmbMedicine.SelectedIndex = 0; // Default to "None"
            UpdateStockLabel();
        }

        private void cmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockLabel();
        }

        private void UpdateStockLabel()
        {
            if (cmbMedicine.SelectedItem == null || cmbMedicine.SelectedItem.ToString() == "None")
            {
                lblStock.Text = "Stock: -";
                lblStock.ForeColor = Color.Gray;
                return;
            }

            string medName = cmbMedicine.SelectedItem.ToString()!;
            int stock = _db.GetMedicineStock(medName);
            lblStock.Text = $"Stock: {stock}";

            lblStock.ForeColor = stock <= 5 ? Color.Red : Color.FromArgb(0, 102, 153);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Patient Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAttendedBy.Text))
            {
                MessageBox.Show("Attended By is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAttendedBy.Focus();
                return;
            }

            string selectedMedicine = cmbMedicine.SelectedItem?.ToString() ?? "None";

            // Optional: warn if stock is 0
            if (selectedMedicine != "None")
            {
                int stock = _db.GetMedicineStock(selectedMedicine);
                if (stock <= 0)
                {
                    MessageBox.Show($"Sorry, {selectedMedicine} is out of stock.", "Out of Stock",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var patient = new Patient
            {
                PatientName = txtPatientName.Text.Trim(),
                Age = (int)numAge.Value,
                CourseOrPosition = txtCourseOrPosition.Text.Trim(),
                VisitDate = dtpVisitDate.Value.Date,
                VisitTime = txtVisitTime.Text.Trim(),
                ChiefComplaint = txtChiefComplaint.Text.Trim(),
                MedicineOrTreatment = selectedMedicine == "None" ? "" : selectedMedicine,
                Remarks = txtRemarks.Text.Trim(),
                AttendedBy = txtAttendedBy.Text.Trim()
            };

            try
            {
                if (_editingPatient == null)
                {
                    _db.AddPatient(patient);
                    MessageBox.Show("Patient record added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    patient.Id = _editingPatient.Id;
                    _db.UpdatePatient(patient);
                    MessageBox.Show("Patient record updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}