using System.Security.Claims;
using CarRental.API.DTOs;
using CarRental.API.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AlquileresController : ControllerBase
{
    private readonly ServicioAlquileres _servicio;

    public AlquileresController(ServicioAlquileres servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("mis-alquileres")]
    public async Task<IActionResult> MisAlquileres()
    {
        int usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _servicio.ObtenerPorUsuarioAsync(usuarioId));
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearAlquilerDto dto)
    {
        int usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var resultado = await _servicio.CrearAlquilerAsync(usuarioId, dto);

        if (resultado.CodigoHttp == 400) return BadRequest(new { mensaje = resultado.Mensaje });
        if (resultado.CodigoHttp == 404) return NotFound(new { mensaje = resultado.Mensaje });
        if (resultado.CodigoHttp == 409) return Conflict(new { mensaje = resultado.Mensaje });

        return StatusCode(201, resultado.Datos);
    }

    [HttpPut("{id}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        int usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var resultado = await _servicio.CancelarAlquilerAsync(id, usuarioId);

        if (resultado.CodigoHttp == 404) return NotFound(new { mensaje = resultado.Mensaje });
        if (resultado.CodigoHttp == 400) return BadRequest(new { mensaje = resultado.Mensaje });

        return Ok(new { mensaje = resultado.Mensaje });
    }
}