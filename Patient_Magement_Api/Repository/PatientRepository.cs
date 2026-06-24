using Microsoft.EntityFrameworkCore;
using Patient_Magement_Api.Data;
using Patient_Magement_Api.DTOs.Patient;
using Patient_Magement_Api.DTOs.PatientRecord;
using Patient_Magement_Api.Interfaces;
using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.Repository;

public class PatientRepository : IPatientRepository
{
   private readonly ApplicationDbContext _context;

    public PatientRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientResponseDto>> GetAllPatients()
    {
        return await _context.Patients
            .Where(x => !x.IsDeleted)
            .Select(x => new PatientResponseDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender
            })
            .ToListAsync();
    }

    public async Task<PatientResponseDto?> GetPatientById(int id)
    {
        return await _context.Patients
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new PatientResponseDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                Records = x.Records.Select(r => new PatientRecordResponseDto
                {
                    Id = r.Id,
                    Diagnosis = r.Diagnosis,
                    Treatment = r.Treatment,
                    VisitDate = r.VisitDate
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PatientResponseDto> CreatePatient(CreatePatientDto request)
    {
        var patient = new Patient
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender
        };

        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();

        return new PatientResponseDto
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender
        };
    }

    public async Task<PatientResponseDto?> UpdatePatient(
        int id,
        UpdatePatientDto request)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (patient == null)
            return null;

        patient.FirstName = request.FirstName;
        patient.LastName = request.LastName;
        patient.DateOfBirth = request.DateOfBirth;
        patient.Gender = request.Gender;

        await _context.SaveChangesAsync();

        return new PatientResponseDto
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender
        };
    }

    public async Task<bool> SoftDeletePatient(int id)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(x => x.Id == id);

        if (patient == null)
            return false;

        patient.IsDeleted = true;

        await _context.SaveChangesAsync();

        return true;
    } 
}