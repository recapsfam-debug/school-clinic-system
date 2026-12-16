namespace SchoolClinicSystem.Forms
{
    partial class PatientForm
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
            lblTitle = new Label();
            lblPatientName = new Label();
            txtPatientName = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            lblCourse = new Label();
            txtCourseOrPosition = new TextBox();
            lblVisitDate = new Label();
            dtpVisitDate = new DateTimePicker();
            lblVisitTime = new Label();
            txtVisitTime = new TextBox();
            lblComplaint = new Label();
            txtChiefComplaint = new TextBox();
            lblMedicine = new Label();
            cmbMedicine = new ComboBox();
            lblStock = new Label();
            lblRemarks = new Label();
            txtRemarks = new TextBox();
            lblAttendedBy = new Label();
            txtAttendedBy = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 153);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Patient Record";
            // 
            // lblPatientName
            // 
            lblPatientName.Location = new Point(30, 75);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(120, 23);
            lblPatientName.TabIndex = 1;
            lblPatientName.Text = "Patient Name *";
            // 
            // txtPatientName
            // 
            txtPatientName.Font = new Font("Segoe UI", 10F);
            txtPatientName.Location = new Point(160, 72);
            txtPatientName.Name = "txtPatientName";
            txtPatientName.Size = new Size(380, 25);
            txtPatientName.TabIndex = 2;
            // 
            // lblAge
            // 
            lblAge.Location = new Point(30, 115);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(120, 23);
            lblAge.TabIndex = 3;
            lblAge.Text = "Age *";
            // 
            // numAge
            // 
            numAge.Font = new Font("Segoe UI", 10F);
            numAge.Location = new Point(160, 112);
            numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(100, 25);
            numAge.TabIndex = 4;
            numAge.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // lblCourse
            // 
            lblCourse.Location = new Point(30, 155);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(120, 23);
            lblCourse.TabIndex = 5;
            lblCourse.Text = "Course / Position";
            // 
            // txtCourseOrPosition
            // 
            txtCourseOrPosition.Font = new Font("Segoe UI", 10F);
            txtCourseOrPosition.Location = new Point(160, 152);
            txtCourseOrPosition.Name = "txtCourseOrPosition";
            txtCourseOrPosition.Size = new Size(380, 25);
            txtCourseOrPosition.TabIndex = 6;
            // 
            // lblVisitDate
            // 
            lblVisitDate.Location = new Point(30, 195);
            lblVisitDate.Name = "lblVisitDate";
            lblVisitDate.Size = new Size(120, 23);
            lblVisitDate.TabIndex = 7;
            lblVisitDate.Text = "Visit Date *";
            // 
            // dtpVisitDate
            // 
            dtpVisitDate.Font = new Font("Segoe UI", 10F);
            dtpVisitDate.Format = DateTimePickerFormat.Short;
            dtpVisitDate.Location = new Point(160, 192);
            dtpVisitDate.Name = "dtpVisitDate";
            dtpVisitDate.Size = new Size(140, 25);
            dtpVisitDate.TabIndex = 8;
            // 
            // lblVisitTime
            // 
            lblVisitTime.Location = new Point(320, 195);
            lblVisitTime.Name = "lblVisitTime";
            lblVisitTime.Size = new Size(50, 23);
            lblVisitTime.TabIndex = 9;
            lblVisitTime.Text = "Time";
            // 
            // txtVisitTime
            // 
            txtVisitTime.Font = new Font("Segoe UI", 10F);
            txtVisitTime.Location = new Point(375, 192);
            txtVisitTime.Name = "txtVisitTime";
            txtVisitTime.Size = new Size(80, 25);
            txtVisitTime.TabIndex = 10;
            // 
            // lblComplaint
            // 
            lblComplaint.Location = new Point(30, 240);
            lblComplaint.Name = "lblComplaint";
            lblComplaint.Size = new Size(120, 23);
            lblComplaint.TabIndex = 11;
            lblComplaint.Text = "Chief Complaint";
            // 
            // txtChiefComplaint
            // 
            txtChiefComplaint.Font = new Font("Segoe UI", 10F);
            txtChiefComplaint.Location = new Point(160, 237);
            txtChiefComplaint.Multiline = true;
            txtChiefComplaint.Name = "txtChiefComplaint";
            txtChiefComplaint.Size = new Size(380, 55);
            txtChiefComplaint.TabIndex = 12;
            // 
            // lblMedicine
            // 
            lblMedicine.Location = new Point(30, 310);
            lblMedicine.Name = "lblMedicine";
            lblMedicine.Size = new Size(120, 23);
            lblMedicine.TabIndex = 13;
            lblMedicine.Text = "Medicine";
            // 
            // cmbMedicine
            // 
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.Font = new Font("Segoe UI", 10F);
            cmbMedicine.FormattingEnabled = true;
            cmbMedicine.Location = new Point(160, 307);
            cmbMedicine.Name = "cmbMedicine";
            cmbMedicine.Size = new Size(250, 25);
            cmbMedicine.TabIndex = 14;
            cmbMedicine.SelectedIndexChanged += cmbMedicine_SelectedIndexChanged;
            // 
            // lblStock
            // 
            lblStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(0, 102, 153);
            lblStock.Location = new Point(430, 310);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(120, 23);
            lblStock.TabIndex = 15;
            lblStock.Text = "Stock: -";
            // 
            // lblRemarks
            // 
            lblRemarks.Location = new Point(30, 355);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(120, 23);
            lblRemarks.TabIndex = 16;
            lblRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            txtRemarks.Font = new Font("Segoe UI", 10F);
            txtRemarks.Location = new Point(160, 352);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(380, 50);
            txtRemarks.TabIndex = 17;
            // 
            // lblAttendedBy
            // 
            lblAttendedBy.Location = new Point(30, 420);
            lblAttendedBy.Name = "lblAttendedBy";
            lblAttendedBy.Size = new Size(120, 23);
            lblAttendedBy.TabIndex = 18;
            lblAttendedBy.Text = "Attended By *";
            // 
            // txtAttendedBy
            // 
            txtAttendedBy.Font = new Font("Segoe UI", 10F);
            txtAttendedBy.Location = new Point(160, 417);
            txtAttendedBy.Name = "txtAttendedBy";
            txtAttendedBy.Size = new Size(380, 25);
            txtAttendedBy.TabIndex = 19;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 122, 204);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(160, 470);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 40);
            btnSave.TabIndex = 20;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(340, 470);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 40);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // PatientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 530);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtAttendedBy);
            Controls.Add(lblAttendedBy);
            Controls.Add(txtRemarks);
            Controls.Add(lblRemarks);
            Controls.Add(lblStock);
            Controls.Add(cmbMedicine);
            Controls.Add(lblMedicine);
            Controls.Add(txtChiefComplaint);
            Controls.Add(lblComplaint);
            Controls.Add(txtVisitTime);
            Controls.Add(lblVisitTime);
            Controls.Add(dtpVisitDate);
            Controls.Add(lblVisitDate);
            Controls.Add(txtCourseOrPosition);
            Controls.Add(lblCourse);
            Controls.Add(numAge);
            Controls.Add(lblAge);
            Controls.Add(txtPatientName);
            Controls.Add(lblPatientName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PatientForm";
            Text = "Patient Form";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblPatientName;
        private TextBox txtPatientName;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblCourse;
        private TextBox txtCourseOrPosition;
        private Label lblVisitDate;
        private DateTimePicker dtpVisitDate;
        private Label lblVisitTime;
        private TextBox txtVisitTime;
        private Label lblComplaint;
        private TextBox txtChiefComplaint;
        private Label lblMedicine;
        private ComboBox cmbMedicine;
        private Label lblStock;
        private Label lblRemarks;
        private TextBox txtRemarks;
        private Label lblAttendedBy;
        private TextBox txtAttendedBy;
        private Button btnSave;
        private Button btnCancel;
    }
}