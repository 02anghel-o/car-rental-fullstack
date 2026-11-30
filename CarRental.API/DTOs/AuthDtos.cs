using System.ComponentModel.DataAnnotations;

namespace CarRental.API.DTOs;

public class RegistroDto
{
    [Required]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Clave { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required, EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Clave { get; set; } = string.Empty;
}

public class RespuestaAuthDto
{
    public string Token { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}