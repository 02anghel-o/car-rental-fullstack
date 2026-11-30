using CarRental.API.Datos;
using CarRental.API.DTOs;
using CarRental.API.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CarRental.API.Servicios;

public class ServicioAlquileres
{
    private readonly ContextoBaseDatos _contexto;

    public ServicioAlquileres(ContextoBaseDatos contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<AlquilerRespuestaDto>> ObtenerPorUsuarioAsync(int usuarioId)
    {
        return await _contexto.Alquileres
            .Include(a => a.Usuario)
            .Include(a => a.Vehiculo)
            .Where(a => a.UsuarioId == usuarioId)
            .OrderByDescending(a => a.Id)
            .Select(a => new AlquilerRespuestaDto
            {
                Id = a.Id,
                UsuarioId = a.UsuarioId,
                NombreCliente = a.Usuario!.NombreCompleto,
                VehiculoId = a.VehiculoId,
                VehiculoDescripcion = $"{a.Vehiculo!.Marca} {a.Vehiculo.Modelo} ({a.Vehiculo.Placa})",
                FechaInicio = a.FechaInicio,
                FechaFin = a.FechaFin,
                TotalDias = a.TotalDias,
                MontoTotal = a.MontoTotal,
                Estado = a.Estado
            })
            .ToListAsync();
    }

    public async Task<(int CodigoHttp, string Mensaje, AlquilerRespuestaDto? Datos)> CrearAlquilerAsync(int usuarioId, CrearAlquilerDto dto)
    {
        if (dto.FechaInicio.Date >= dto.FechaFin.Date)
            return (400, "La fecha de fin debe ser posterior a la fecha de inicio.", null);

        var usuario = await _contexto.Usuarios.FindAsync(usuarioId);
        if (usuario == null)
            return (404, "El usuario no existe.", null);

        var vehiculo = await _contexto.Vehiculos.FindAsync(dto.VehiculoId);
        if (vehiculo == null)
            return (404, "El vehículo solicitado no existe.", null);

        bool ocupado = await _contexto.Alquileres.AnyAsync(a =>
            a.VehiculoId == dto.VehiculoId &&
            a.Estado == "Activo" &&
            dto.FechaInicio < a.FechaFin &&
            dto.FechaFin > a.FechaInicio);

        if (ocupado)
            return (409, "El vehículo ya está alquilado en ese rango de fechas.", null);

        int dias = (dto.FechaFin.Date - dto.FechaInicio.Date).Days;
        decimal total = dias * vehiculo.TarifaDiaria;

        var alquiler = new Alquiler
        {
            UsuarioId = usuarioId,
            VehiculoId = dto.VehiculoId,
            FechaInicio = dto.FechaInicio.Date,
            FechaFin = dto.FechaFin.Date,
            TotalDias = dias,
            MontoTotal = total,
            Estado = "Activo"
        };

        _contexto.Alquileres.Add(alquiler);
        await _contexto.SaveChangesAsync();

        var respuesta = new AlquilerRespuestaDto
        {
            Id = alquiler.Id,
            UsuarioId = usuario.Id,
            NombreCliente = usuario.NombreCompleto,
            VehiculoId = vehiculo.Id,
            VehiculoDescripcion = $"{vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Placa})",
            FechaInicio = alquiler.FechaInicio,
            FechaFin = alquiler.FechaFin,
            TotalDias = alquiler.TotalDias,
            MontoTotal = alquiler.MontoTotal,
            Estado = alquiler.Estado
        };

        return (201, "Alquiler registrado exitosamente.", respuesta);
    }
    public async Task<(int CodigoHttp, string Mensaje)> CancelarAlquilerAsync(int alquilerId, int usuarioId)
    {
        var alquiler = await _contexto.Alquileres.FirstOrDefaultAsync(a => a.Id == alquilerId && a.UsuarioId == usuarioId);
        if (alquiler == null)
            return (404, "Alquiler no encontrado.");

        if (alquiler.Estado == "Cancelado")
            return (400, "El alquiler ya se encuentra cancelado.");

        alquiler.Estado = "Cancelado";
        await _contexto.SaveChangesAsync();
        return (200, "Alquiler cancelado correctamente.");
    }
}