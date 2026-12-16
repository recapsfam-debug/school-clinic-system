namespace SchoolClinicSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string CourseOrPosition { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; }
        public string VisitTime { get; set; } = string.Empty;
        public string ChiefComplaint { get; set; } = string.Empty;
        public string MedicineOrTreatment { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string AttendedBy { get; set; } = string.Empty;
    }
}