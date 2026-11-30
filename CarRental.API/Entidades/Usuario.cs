using System.ComponentModel.DataAnnotations;

namespace CarRental.API.Entidades;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string ClaveHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Rol { get; set; } = "Cliente";

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ICollection<Alquiler> Alquileres { get; set; } = new List<Alquiler>();
}