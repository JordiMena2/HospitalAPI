using HospitalAPI.Application.DTOs.Especialidades;
using HospitalAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.API.Controllers;

[ApiController]
[Route("api/especialidades")]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _servicio;

    public EspecialidadesController(IEspecialidadService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<EspecialidadDto>>> Listar(
        [FromQuery] bool soloActivos = true,
        CancellationToken ct = default)
    {
        var especialidades = await _servicio.ListarAsync(soloActivos, ct);
        return Ok(especialidades);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EspecialidadDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var especialidad = await _servicio.ObtenerPorIdAsync(id, ct);
        return Ok(especialidad);
    }

    [HttpPost]
    public async Task<ActionResult<EspecialidadDto>> Crear(CrearEspecialidadDto dto, CancellationToken ct)
    {
        var creada = await _servicio.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EspecialidadDto>> Actualizar(
        int id,
        ActualizarEspecialidadDto dto,
        CancellationToken ct)
    {
        var actualizada = await _servicio.ActualizarAsync(id, dto, ct);
        return Ok(actualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await _servicio.DesactivarAsync(id, ct);
        return NoContent();
    }
}