namespace Patient_Magement_Api.DTOs.PatientRecord;

public class PatientRecordResponseDto
{ 
    public int Id { get; set; }

    public int PatientId { get; set; }

    public string Diagnosis { get; set; }

    public string Treatment { get; set; }

    public DateTime VisitDate { get; set; }
}