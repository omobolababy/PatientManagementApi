using Microsoft.EntityFrameworkCore;
using Patient_Magement_Api.Data;
using Patient_Magement_Api.DTOs.PatientRecord;
using Patient_Magement_Api.Interfaces;
using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.Repository;

public class PatientRecordRepository : IPatientRecordRepository
{
     private readonly ApplicationDbContext _context;

    public PatientRecordRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientRecordResponseDto>> GetPatientRecords(
        int patientId)
    {
        return await _context.PatientRecords
            .Where(x => x.PatientId == patientId)
            .Select(x => new PatientRecordResponseDto
            {
                Id = x.Id,
                PatientId = x.PatientId,
                Diagnosis = x.Diagnosis,
                Treatment = x.Treatment,
                VisitDate = x.VisitDate
            })
            .ToListAsync();
    }

    public async Task<PatientRecordResponseDto> CreateRecord(
        CreatePatientRecordDto request)
    {
        var record = new PatientRecord
        {
            PatientId = request.PatientId,
            Diagnosis = request.Diagnosis,
            Treatment = request.Treatment,
            VisitDate = request.VisitDate
        };

        await _context.PatientRecords.AddAsync(record);
        await _context.SaveChangesAsync();

        return new PatientRecordResponseDto
        {
            Id = record.Id,
            PatientId = record.PatientId,
            Diagnosis = record.Diagnosis,
            Treatment = record.Treatment,
            VisitDate = record.VisitDate
        };
    }

    public async Task<PatientRecordResponseDto?> UpdateRecord(
        int id,
        UpdatePatientRecordDto request)
    {
        var record = await _context.PatientRecords
            .FirstOrDefaultAsync(x => x.Id == id);

        if (record == null)
            return null;

        record.Diagnosis = request.Diagnosis;
        record.Treatment = request.Treatment;
        record.VisitDate = request.VisitDate;

        await _context.SaveChangesAsync();

        return new PatientRecordResponseDto
        {
            Id = record.Id,
            PatientId = record.PatientId,
            Diagnosis = record.Diagnosis,
            Treatment = record.Treatment,
            VisitDate = record.VisitDate
        };
    }
}