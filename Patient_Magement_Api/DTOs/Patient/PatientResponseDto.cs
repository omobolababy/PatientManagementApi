using Patient_Magement_Api.DTOs.PatientRecord;
using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.DTOs.Patient;

public class PatientResponseDto
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public List<PatientRecordResponseDto> Records { get; set; } = new();
}