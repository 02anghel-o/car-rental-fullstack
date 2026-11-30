using CarRental.API.DTOs;
using CarRental.API.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiculosController : ControllerBase
{
    private readonly ServicioVehiculos _servicio;

    public VehiculosController(ServicioVehiculos servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _servicio.ObtenerTodosAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var vehiculo = await _servicio.ObtenerPorIdAsync(id);
        if (vehiculo == null) return NotFound(new { mensaje = "Vehículo no encontrado." });
        return Ok(vehiculo);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] VehiculoDto dto)
    {
        var resultado = await _servicio.CrearAsync(dto);
        if (!resultado.Exito)
            return BadRequest(new { mensaje = resultado.Mensaje });

        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Datos!.Id }, resultado.Datos);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] VehiculoDto dto)
    {
        var resultado = await _servicio.ActualizarAsync(id, dto);
        if (!resultado.Exito)
            return BadRequest(new { mensaje = resultado.Mensaje });

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _servicio.EliminarAsync(id);
        if (!eliminado) return NotFound(new { mensaje = "Vehículo no encontrado." });
        return NoContent();
    }
}