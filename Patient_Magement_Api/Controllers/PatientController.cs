using Microsoft.AspNetCore.Mvc;
using Patient_Magement_Api.DTOs.Patient;
using Patient_Magement_Api.Interfaces;

namespace Patient_Magement_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly IPatientRepository _repository;

    public PatientController(IPatientRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePatient(CreatePatientDto dto)
    {
        return Ok(await _repository.CreatePatient(dto));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _repository.GetAllPatients());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        return Ok(await _repository.GetPatientById(id));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto)
    {
        return Ok(await _repository.UpdatePatient(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
       return Ok(await _repository.SoftDeletePatient(id));
    }
}