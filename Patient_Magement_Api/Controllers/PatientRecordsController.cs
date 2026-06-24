using Microsoft.AspNetCore.Mvc;
using Patient_Magement_Api.DTOs.PatientRecord;
using Patient_Magement_Api.Interfaces;

namespace Patient_Magement_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientRecordsController : ControllerBase
{
    private readonly IPatientRecordRepository _repository;

    public PatientRecordsController(
        IPatientRecordRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRecord(CreatePatientRecordDto dto)
    {
        return Ok(await _repository.CreateRecord(dto));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetPatientRecords(int patientId)
    {

        return Ok(await _repository.GetPatientRecords(patientId));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int Id, UpdatePatientRecordDto dto)
    {
       return Ok(await _repository.UpdateRecord(Id, dto));
    }
    
}