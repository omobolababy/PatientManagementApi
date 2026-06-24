using Patient_Magement_Api.DTOs.PatientRecord;

namespace Patient_Magement_Api.Model;

public class Patient
{
    public int Id { get; set; }

    public string FirstName { get; set; } 

    public string LastName { get; set; } 

    public int Age { get; set; }
    
     public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public bool IsDeleted { get; set; } = false;

    public ICollection<PatientRecord> Records { get; set; }
        = new List<PatientRecord>();
}