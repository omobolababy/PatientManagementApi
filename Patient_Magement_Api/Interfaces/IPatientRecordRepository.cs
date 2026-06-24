using Patient_Magement_Api.DTOs.PatientRecord;

namespace Patient_Magement_Api.Interfaces;

public interface IPatientRecordRepository
{
    Task<PatientRecordResponseDto> CreateRecord(CreatePatientRecordDto dto);

    Task<List<PatientRecordResponseDto>> GetPatientRecords(int patientId);

    Task<PatientRecordResponseDto> UpdateRecord(int id, UpdatePatientRecordDto dto);
}