using Microsoft.EntityFrameworkCore;
using servidor_dotnet.Datos;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Servicios;

public class ProyectosServicio
{
    private InnovationHubContext contexto;

    public ProyectosServicio(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    // Preparar los datos del proyecto.
    private IQueryable<ProyectoDto> PrepararConsulta(
        IQueryable<Proyecto> consulta)
    {
        return consulta.Select(p => new ProyectoDto(
            p.Id.ToString(),
            p.IniciativaId.ToString(),
            p.Nombre,
            p.Descripcion,
            p.Objetivo,
            p.FechaInicio,
            p.PropietarioId.ToString(),
            p.Miembros.Select(m => m.Id.ToString()).ToList(),
            p.Estado,
            p.RepositorioUrl,
            p.FechaCreacion
        ));
    }

    // Consultar los proyectos del usuario.
    public async Task<List<ProyectoDto>> ListarAsync(int usuarioId)
    {
        IQueryable<Proyecto> consulta = contexto.Proyectos
            .Where(p => p.Miembros.Any(m => m.Id == usuarioId))
            .OrderByDescending(p => p.FechaCreacion);

        return await PrepararConsulta(consulta).ToListAsync();
    }

    // Comprobar si existe el proyecto.
    public async Task<bool> ExisteAsync(int id)
    {
        return await contexto.Proyectos
            .AnyAsync(p => p.Id == id);
    }

    // Consultar el detalle de un proyecto.
    public async Task<ProyectoDto?> ConsultarAsync(
        int id, int usuarioId)
    {
        IQueryable<Proyecto> consulta = contexto.Proyectos
            .Where(p => p.Id == id &&
                p.Miembros.Any(m => m.Id == usuarioId));

        return await PrepararConsulta(consulta)
            .FirstOrDefaultAsync();
    }
}