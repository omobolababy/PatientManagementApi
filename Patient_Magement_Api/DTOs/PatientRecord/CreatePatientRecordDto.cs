namespace Patient_Magement_Api.DTOs.PatientRecord;

public class CreatePatientRecordDto
{
    public int PatientId { get; set; }

    public string Diagnosis { get; set; }

    public string Treatment { get; set; }

    public DateTime VisitDate { get; set; }
}