using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.DTOs.Patient;

public class CreatePatientDto
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }
}