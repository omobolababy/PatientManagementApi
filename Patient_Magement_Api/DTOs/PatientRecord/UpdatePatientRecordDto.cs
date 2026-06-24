namespace Patient_Magement_Api.DTOs.PatientRecord;

public class UpdatePatientRecordDto
{
    public string Diagnosis { get; set; }

    public string Treatment { get; set; }

    public DateTime VisitDate { get; set; }
}