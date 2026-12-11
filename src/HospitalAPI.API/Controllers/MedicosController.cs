using HospitalAPI.Application.DTOs.Medicos;
using HospitalAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.API.Controllers;

[ApiController]
[Route("api/medicos")]
public class MedicosController : ControllerBase
{
    private readonly IMedicoService _servicio;

    public MedicosController(IMedicoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<MedicoDto>>> Listar(
        [FromQuery] bool soloActivos = true,
        [FromQuery] int? especialidadId = null,
        CancellationToken ct = default)
    {
        var medicos = await _servicio.ListarAsync(soloActivos, especialidadId, ct);
        return Ok(medicos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MedicoDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var medico = await _servicio.ObtenerPorIdAsync(id, ct);
        return Ok(medico);
    }

    [HttpPost]
    public async Task<ActionResult<MedicoDto>> Crear(CrearMedicoDto dto, CancellationToken ct)
    {
        var creado = await _servicio.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MedicoDto>> Actualizar(
        int id,
        ActualizarMedicoDto dto,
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