using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarRental.API.Datos;
using CarRental.API.DTOs;
using CarRental.API.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CarRental.API.Servicios;

public class ServicioAuth
{
    private readonly ContextoBaseDatos _contexto;
    private readonly IConfiguration _config;

    public ServicioAuth(ContextoBaseDatos contexto, IConfiguration config)
    {
        _contexto = contexto;
        _config = config;
    }

    public async Task<(bool Exito, string Mensaje, RespuestaAuthDto? Datos)> RegistrarAsync(RegistroDto dto)
    {
        if (await _contexto.Usuarios.AnyAsync(u => u.Correo == dto.Correo))
            return (false, "El correo ya se encuentra registrado.", null);

        var nuevoUsuario = new Usuario
        {
            NombreCompleto = dto.NombreCompleto,
            Correo = dto.Correo,
            ClaveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave),
            Rol = "Cliente"
        };

        _contexto.Usuarios.Add(nuevoUsuario);
        await _contexto.SaveChangesAsync();

        var token = GenerarToken(nuevoUsuario);
        return (true, "Usuario registrado correctamente.", new RespuestaAuthDto
        {
            Token = token,
            UsuarioId = nuevoUsuario.Id,
            NombreCompleto = nuevoUsuario.NombreCompleto,
            Correo = nuevoUsuario.Correo,
            Rol = nuevoUsuario.Rol
        });
    }

    public async Task<(bool Exito, string Mensaje, RespuestaAuthDto? Datos)> IniciarSesionAsync(LoginDto dto)
    {
        var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Correo == dto.Correo);
        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash))
            return (false, "Credenciales incorrectas.", null);

        var token = GenerarToken(usuario);
        return (true, "Inicio de sesión exitoso.", new RespuestaAuthDto
        {
            Token = token,
            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Correo = usuario.Correo,
            Rol = usuario.Rol
        });
    }

    private string GenerarToken(Usuario usuario)
    {
        var claveSecreta = _config["Jwt:ClaveSecreta"]!;
        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
        var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Emisor"],
            audience: _config["Jwt:Audiencia"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credenciales
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}