namespace Patient_Magement_Api.Model;

public class PatientRecord
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public string Diagnosis { get; set; }

    public string Treatment { get; set; } 

    public DateTime VisitDate { get; set; } 
    
    public Patient Patient { get; set; } 
}