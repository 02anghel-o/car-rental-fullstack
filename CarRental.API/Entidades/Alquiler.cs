namespace CarRental.API.Entidades;

public class Alquiler
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public int VehiculoId { get; set; }
    public Vehiculo? Vehiculo { get; set; }

    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    public int TotalDias { get; set; }
    public decimal MontoTotal { get; set; }

    public string Estado { get; set; } = "Activo";
}