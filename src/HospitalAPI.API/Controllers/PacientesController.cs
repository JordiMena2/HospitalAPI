using HospitalAPI.Application.DTOs.Pacientes;
using HospitalAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.API.Controllers;

[ApiController]
[Route("api/pacientes")]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _servicio;

    public PacientesController(IPacienteService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<PacienteDto>>> Listar(
        [FromQuery] bool soloActivos = true,
        CancellationToken ct = default)
    {
        var pacientes = await _servicio.ListarAsync(soloActivos, ct);
        return Ok(pacientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PacienteDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var paciente = await _servicio.ObtenerPorIdAsync(id, ct);
        return Ok(paciente);
    }

    [HttpPost]
    public async Task<ActionResult<PacienteDto>> Crear(CrearPacienteDto dto, CancellationToken ct)
    {
        var creado = await _servicio.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PacienteDto>> Actualizar(
        int id,
        ActualizarPacienteDto dto,
        CancellationToken ct)
    {
        var actualizado = await _servicio.ActualizarAsync(id, dto, ct);
        return Ok(actualizado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await _servicio.DesactivarAsync(id, ct);
        return NoContent();
    }
}