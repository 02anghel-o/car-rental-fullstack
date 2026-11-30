using System.ComponentModel.DataAnnotations;

namespace CarRental.API.DTOs;

public class CrearAlquilerDto
{
    [Required]
    public int VehiculoId { get; set; }

    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFin { get; set; }
}

public class AlquilerRespuestaDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int VehiculoId { get; set; }
    public string VehiculoDescripcion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int TotalDias { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
}