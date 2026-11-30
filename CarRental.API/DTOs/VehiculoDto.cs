using System.ComponentModel.DataAnnotations;

namespace CarRental.API.DTOs;

public class VehiculoDto
{
    public int Id { get; set; }

    [Required]
    public string Marca { get; set; } = string.Empty;

    [Required]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    public string Placa { get; set; } = string.Empty;

    [Range(1, 10000)]
    public decimal TarifaDiaria { get; set; }

    public int AnioFabricacion { get; set; }
    public bool Disponible { get; set; } = true;
}