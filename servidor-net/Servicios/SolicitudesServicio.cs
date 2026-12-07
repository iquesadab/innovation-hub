using Microsoft.EntityFrameworkCore;
using servidor_dotnet.Datos;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Servicios;

public class SolicitudesServicio
{
    private InnovationHubContext contexto;

    public SolicitudesServicio(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    // Validar los datos de la solicitud.
    public async Task<List<string>> ValidarAsync(
        SolicitudEntradaDto datos)
    {
        List<string> errores = new List<string>();

        string motivo = datos.Motivo?.Trim() ?? "";
        string experiencia = datos.Experiencia?.Trim() ?? "";
        string disponibilidad = datos.Disponibilidad?.Trim() ?? "";

        if (motivo.Length < 10 || motivo.Length > 1000)
        {
            errores.Add("Revise la longitud del motivo.");
        }

        if (experiencia.Length > 1000)
        {
            errores.Add("Revise la longitud de la experiencia.");
        }

        if (disponibilidad.Length < 3 ||
            disponibilidad.Length > 200)
        {
            errores.Add("Revise la disponibilidad ingresada.");
        }

        List<string> competencias = datos.Competencias ?? [];

        if (competencias.Count > 20 ||
            competencias.Any(c => c == null ||
                c.Trim().Length < 2 ||
                c.Trim().Length > 50))
        {
            errores.Add("Las competencias no son válidas.");
        }
        else
        {
            List<string> nombres = competencias
                .Select(c => c.Trim().ToLower())
                .ToList();

            if (nombres.Distinct().Count() != nombres.Count)
            {
                errores.Add("No puede repetir competencias.");
            }
            else
            {
                int cantidad = await contexto.Competencias
                    .CountAsync(c =>
                        nombres.Contains(c.Nombre.ToLower()));

                if (cantidad != nombres.Count)
                {
                    errores.Add(
                        "Una o más competencias no están disponibles.");
                }
            }
        }

        return errores;
    }

    // Buscar una iniciativa.
    public async Task<Iniciativa?> BuscarIniciativaAsync(int id)
    {
        return await contexto.Iniciativas.FindAsync(id);
    }

    // Buscar una solicitud.
    public async Task<Solicitud?> BuscarAsync(int id)
    {
        return await contexto.Solicitudes.FindAsync(id);
    }

    // Comprobar si el usuario ya pertenece a la iniciativa.
    public async Task<bool> EsMiembroAsync(
        int iniciativaId,
        int usuarioId)
    {
        return await contexto.IniciativaMiembros
            .AnyAsync(m =>
                m.IniciativaId == iniciativaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == "activo");
    }

    // Comprobar si existe una solicitud pendiente.
    public async Task<bool> ExistePendienteAsync(
        int iniciativaId,
        int usuarioId)
    {
        return await contexto.Solicitudes
            .AnyAsync(s =>
                s.IniciativaId == iniciativaId &&
                s.UsuarioId == usuarioId &&
                s.Estado == "pendiente");
    }

    // Preparar los datos de salida.
    private IQueryable<SolicitudDto> PrepararConsulta(
        IQueryable<Solicitud> consulta)
    {
        return consulta.Select(s => new SolicitudDto(
            s.Id.ToString(),
            s.IniciativaId.ToString(),
            s.UsuarioId.ToString(),
            s.Motivo,
            s.Experiencia ?? "",
            s.Disponibilidad,
            s.Competencias
                .Select(c => c.Nombre)
                .ToList(),
            s.Estado,
            s.FechaCreacion,
            s.FechaModificacion
        ));
    }

    // Consultar una solicitud.
    public async Task<SolicitudDto?> ConsultarAsync(int id)
    {
        return await PrepararConsulta(
            contexto.Solicitudes.Where(s => s.Id == id))
            .FirstOrDefaultAsync();
    }

    // Consultar las solicitudes del usuario.
    public async Task<List<SolicitudDto>> ListarMisSolicitudesAsync(
        int usuarioId)
    {
        IQueryable<Solicitud> consulta = contexto.Solicitudes
            .Where(s => s.UsuarioId == usuarioId)
            .OrderByDescending(s => s.FechaCreacion);

        return await PrepararConsulta(consulta)
            .ToListAsync();
    }

    // Consultar las solicitudes recibidas.
    public async Task<List<SolicitudDto>> ListarPorIniciativaAsync(
        int iniciativaId,
        string estado)
    {
        IQueryable<Solicitud> consulta = contexto.Solicitudes
            .Where(s => s.IniciativaId == iniciativaId);

        if (!string.IsNullOrWhiteSpace(estado))
        {
            consulta = consulta.Where(s => s.Estado == estado);
        }

        consulta = consulta
            .OrderByDescending(s => s.FechaCreacion);

        return await PrepararConsulta(consulta)
            .ToListAsync();
    }

    // Asignar los datos generales.
    private void AsignarDatos(
        Solicitud solicitud,
        SolicitudEntradaDto datos)
    {
        solicitud.Motivo = datos.Motivo!.Trim();
        solicitud.Experiencia = datos.Experiencia?.Trim() ?? "";
        solicitud.Disponibilidad = datos.Disponibilidad!.Trim();
        solicitud.FechaModificacion = DateTime.Now;
    }

    // Asignar las competencias seleccionadas.
    private async Task AsignarCompetenciasAsync(
        Solicitud solicitud,
        List<string>? competencias)
    {
        List<string> nombres = (competencias ?? [])
            .Select(c => c.Trim().ToLower())
            .ToList();

        List<Competencia> seleccionadas =
            await contexto.Competencias
                .Where(c => nombres.Contains(c.Nombre.ToLower()))
                .ToListAsync();

        solicitud.Competencias.Clear();

        foreach (Competencia competencia in seleccionadas)
        {
            solicitud.Competencias.Add(competencia);
        }
    }

    // Crear una solicitud de participación.
    public async Task<SolicitudDto> CrearAsync(
        int iniciativaId,
        int usuarioId,
        SolicitudEntradaDto datos)
    {
        Solicitud nueva = new Solicitud
        {
            IniciativaId = iniciativaId,
            UsuarioId = usuarioId,
            Estado = "pendiente",
            FechaCreacion = DateTime.Now
        };

        AsignarDatos(nueva, datos);

        await AsignarCompetenciasAsync(
            nueva, datos.Competencias);

        contexto.Solicitudes.Add(nueva);

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(nueva.Id))!;
    }

    // Modificar una solicitud pendiente.
    public async Task<SolicitudDto> ModificarAsync(
        Solicitud solicitud,
        SolicitudEntradaDto datos)
    {
        await contexto.Entry(solicitud)
            .Collection(s => s.Competencias)
            .LoadAsync();

        AsignarDatos(solicitud, datos);

        await AsignarCompetenciasAsync(
            solicitud, datos.Competencias);

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(solicitud.Id))!;
    }

    // Cancelar una solicitud.
    public async Task<SolicitudDto> CancelarAsync(
        Solicitud solicitud)
    {
        solicitud.Estado = "cancelada";
        solicitud.FechaModificacion = DateTime.Now;

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(solicitud.Id))!;
    }

    // Aceptar o rechazar una solicitud.
    public async Task<SolicitudDto> RevisarAsync(
        Solicitud solicitud,
        Iniciativa iniciativa,
        string decision)
    {
        solicitud.Estado = decision;
        solicitud.FechaModificacion = DateTime.Now;

        if (decision == "aceptada")
        {
            IniciativaMiembro? miembro =
                await contexto.IniciativaMiembros.FindAsync(
                    solicitud.IniciativaId,
                    solicitud.UsuarioId);

            if (miembro == null)
            {
                miembro = new IniciativaMiembro
                {
                    IniciativaId = solicitud.IniciativaId,
                    UsuarioId = solicitud.UsuarioId,
                    Rol = "Integrante",
                    Estado = "activo",
                    FechaIncorporacion = DateTime.Now
                };

                contexto.IniciativaMiembros.Add(miembro);
            }
            else
            {
                miembro.Estado = "activo";
                miembro.FechaIncorporacion = DateTime.Now;
            }

            iniciativa.FechaModificacion = DateTime.Now;
        }

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(solicitud.Id))!;
    }
}