namespace CMSApi.DTOs.PatientDTOs
{
    public class AllPatientsDto
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public string? InsuranceCompanyName { get; set; }
        public string? InsurancePolicyNumber { get; set; }
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }
}