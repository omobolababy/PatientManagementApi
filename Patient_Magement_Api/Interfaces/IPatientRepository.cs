using Patient_Magement_Api.DTOs.Patient;
using Patient_Magement_Api.DTOs.PatientRecord;
using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.Interfaces;

public interface IPatientRepository
{
    Task<PatientResponseDto> CreatePatient(CreatePatientDto dto);

    Task<List<PatientResponseDto>> GetAllPatients();

    Task<PatientResponseDto?> GetPatientById(int id);

    Task<PatientResponseDto> UpdatePatient(int id, UpdatePatientDto dto);

    Task<bool> SoftDeletePatient(int id);
}