using CarRental.API.Datos;
using CarRental.API.DTOs;
using CarRental.API.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CarRental.API.Servicios;

public class ServicioVehiculos
{
    private readonly ContextoBaseDatos _contexto;

    public ServicioVehiculos(ContextoBaseDatos contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<VehiculoDto>> ObtenerTodosAsync()
    {
        return await _contexto.Vehiculos
            .Select(v => new VehiculoDto
            {
                Id = v.Id,
                Marca = v.Marca,
                Modelo = v.Modelo,
                Placa = v.Placa,
                TarifaDiaria = v.TarifaDiaria,
                AnioFabricacion = v.AnioFabricacion,
                Disponible = v.Disponible
            })
            .ToListAsync();
    }

    public async Task<VehiculoDto?> ObtenerPorIdAsync(int id)
    {
        var v = await _contexto.Vehiculos.FindAsync(id);
        if (v == null) return null;

        return new VehiculoDto
        {
            Id = v.Id,
            Marca = v.Marca,
            Modelo = v.Modelo,
            Placa = v.Placa,
            TarifaDiaria = v.TarifaDiaria,
            AnioFabricacion = v.AnioFabricacion,
            Disponible = v.Disponible
        };
    }

    public async Task<(bool Exito, string Mensaje, VehiculoDto? Datos)> CrearAsync(VehiculoDto dto)
    {
        int anioLimite = DateTime.Now.Year - 5;
        int anioMaximo = DateTime.Now.Year + 1;

        if (dto.AnioFabricacion < anioLimite || dto.AnioFabricacion > anioMaximo)
            return (false, $"El año de fabricación debe estar entre {anioLimite} y {anioMaximo}.", null);

        if (await _contexto.Vehiculos.AnyAsync(v => v.Placa == dto.Placa.ToUpper()))
            return (false, "Ya existe un vehículo registrado con esa placa.", null);

        var entidad = new Vehiculo
        {
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Placa = dto.Placa.ToUpper(),
            TarifaDiaria = dto.TarifaDiaria,
            AnioFabricacion = dto.AnioFabricacion,
            Disponible = true
        };

        _contexto.Vehiculos.Add(entidad);
        await _contexto.SaveChangesAsync();

        dto.Id = entidad.Id;
        dto.Placa = entidad.Placa;
        return (true, "Vehículo registrado.", dto);
    }

    public async Task<(bool Exito, string Mensaje)> ActualizarAsync(int id, VehiculoDto dto)
    {
        var entidad = await _contexto.Vehiculos.FindAsync(id);
        if (entidad == null)
            return (false, "Vehículo no encontrado.");

        int anioLimite = DateTime.Now.Year - 5;
        int anioMaximo = DateTime.Now.Year + 1;

        if (dto.AnioFabricacion < anioLimite || dto.AnioFabricacion > anioMaximo)
            return (false, $"El año de fabricación debe estar entre {anioLimite} y {anioMaximo}.");

        entidad.Marca = dto.Marca;
        entidad.Modelo = dto.Modelo;
        entidad.Placa = dto.Placa.ToUpper();
        entidad.TarifaDiaria = dto.TarifaDiaria;
        entidad.AnioFabricacion = dto.AnioFabricacion;
        entidad.Disponible = dto.Disponible;

        await _contexto.SaveChangesAsync();
        return (true, "Vehículo actualizado.");
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var entidad = await _contexto.Vehiculos.FindAsync(id);
        if (entidad == null) return false;

        _contexto.Vehiculos.Remove(entidad);
        await _contexto.SaveChangesAsync();
        return true;
    }
}