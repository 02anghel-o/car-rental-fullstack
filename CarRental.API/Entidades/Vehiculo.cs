using System.ComponentModel.DataAnnotations;

namespace CarRental.API.Entidades;

public class Vehiculo
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string Placa { get; set; } = string.Empty;

    public decimal TarifaDiaria { get; set; }

    public int AnioFabricacion { get; set; }

    public bool Disponible { get; set; } = true;

    public ICollection<Alquiler> Alquileres { get; set; } = new List<Alquiler>();
}