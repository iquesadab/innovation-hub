using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;
using servidor_dotnet.Servicios;

namespace servidor_dotnet.Controllers;

[ApiController]
[Authorize]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private SolicitudesServicio servicio;

    public SolicitudesController(SolicitudesServicio servicio)
    {
        this.servicio = servicio;
    }

    // Obtener el usuario autenticado.
    private int UsuarioId()
    {
        return int.Parse(User.FindFirst("sub")!.Value);
    }

    // Preparar las respuestas de error.
    private ActionResult ResponderError(
        int estado,
        string codigo,
        string mensaje)
    {
        return StatusCode(estado, new RespuestaErrorDto(
            new ErrorDto(codigo, mensaje)
        ));
    }

    // Crear una solicitud.
    [HttpPost("iniciativas/{iniciativaId}")]
    public async Task<ActionResult> Crear(
        string iniciativaId,
        SolicitudEntradaDto datos)
    {
        if (!int.TryParse(iniciativaId, out int id) || id < 1)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El identificador no es válido."
            );
        }

        Iniciativa? iniciativa =
            await servicio.BuscarIniciativaAsync(id);

        if (iniciativa == null)
        {
            return ResponderError(
                404,
                "INICIATIVA_NO_ENCONTRADA",
                "No se encontró la iniciativa."
            );
        }

        if (iniciativa.Estado != "abierta")
        {
            return ResponderError(
                409,
                "INICIATIVA_NO_DISPONIBLE",
                "La iniciativa no está disponible para recibir solicitudes."
            );
        }

        int usuarioId = UsuarioId();

        if (iniciativa.PropietarioId == usuarioId)
        {
            return ResponderError(
                409,
                "SOLICITUD_NO_PERMITIDA",
                "No puede solicitar participar en su propia iniciativa."
            );
        }

        if (await servicio.EsMiembroAsync(id, usuarioId))
        {
            return ResponderError(
                409,
                "USUARIO_YA_ES_MIEMBRO",
                "Ya forma parte de esta iniciativa."
            );
        }

        if (iniciativa.Visibilidad == "privada" ||
            iniciativa.Visibilidad == "institucional")
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "No puede solicitar participación en esta iniciativa."
            );
        }

        if (await servicio.ExistePendienteAsync(id, usuarioId))
        {
            return ResponderError(
                409,
                "SOLICITUD_DUPLICADA",
                "Ya tiene una solicitud pendiente para esta iniciativa."
            );
        }

        List<string> errores =
            await servicio.ValidarAsync(datos);

        if (errores.Count > 0)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                string.Join(" ", errores)
            );
        }

        try
        {
            SolicitudDto solicitud =
                await servicio.CrearAsync(id, usuarioId, datos);

            return StatusCode(201, new
            {
                mensaje = "Solicitud creada correctamente.",
                solicitud
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql &&
                  (sql.Number == 2601 || sql.Number == 2627))
        {
            return ResponderError(
                409,
                "SOLICITUD_DUPLICADA",
                "Ya tiene una solicitud pendiente para esta iniciativa."
            );
        }
    }

    // Consultar mis solicitudes.
    [HttpGet("mis-solicitudes")]
    public async Task<ActionResult> ListarMisSolicitudes()
    {
        List<SolicitudDto> solicitudes =
            await servicio.ListarMisSolicitudesAsync(UsuarioId());

        return Ok(new { solicitudes });
    }

    // Consultar las solicitudes recibidas.
    [HttpGet("iniciativas/{iniciativaId}")]
    public async Task<ActionResult> ListarPorIniciativa(
        string iniciativaId,
        [FromQuery] string? estado)
    {
        if (!int.TryParse(iniciativaId, out int id) || id < 1)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El identificador no es válido."
            );
        }

        Iniciativa? iniciativa =
            await servicio.BuscarIniciativaAsync(id);

        if (iniciativa == null)
        {
            return ResponderError(
                404,
                "INICIATIVA_NO_ENCONTRADA",
                "No se encontró la iniciativa."
            );
        }

        if (iniciativa.PropietarioId != UsuarioId())
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "Solo el propietario puede consultar estas solicitudes."
            );
        }

        string[] estadosPermitidos =
            ["pendiente", "aceptada", "rechazada", "cancelada"];

        estado = estado ?? "";

        if (estado != "" && !estadosPermitidos.Contains(estado))
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El estado de la solicitud no es válido."
            );
        }

        List<SolicitudDto> solicitudes =
            await servicio.ListarPorIniciativaAsync(id, estado);

        return Ok(new { solicitudes });
    }

    // Modificar una solicitud.
    [HttpPut("{id}")]
    public async Task<ActionResult> Modificar(
        string id,
        SolicitudEntradaDto datos)
    {
        if (!int.TryParse(id, out int identificador) ||
            identificador < 1)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El identificador no es válido."
            );
        }

        Solicitud? existente =
            await servicio.BuscarAsync(identificador);

        if (existente == null)
        {
            return ResponderError(
                404,
                "SOLICITUD_NO_ENCONTRADA",
                "No se encontró la solicitud."
            );
        }

        if (existente.UsuarioId != UsuarioId())
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "No puede modificar una solicitud de otro usuario."
            );
        }

        if (existente.Estado != "pendiente")
        {
            return ResponderError(
                409,
                "SOLICITUD_NO_EDITABLE",
                "Solo puede modificar solicitudes pendientes."
            );
        }

        List<string> errores =
            await servicio.ValidarAsync(datos);

        if (errores.Count > 0)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                string.Join(" ", errores)
            );
        }

        SolicitudDto solicitud =
            await servicio.ModificarAsync(existente, datos);

        return Ok(new
        {
            mensaje = "Solicitud actualizada correctamente.",
            solicitud
        });
    }

    // Cancelar una solicitud.
    [HttpPatch("{id}/cancelar")]
    public async Task<ActionResult> Cancelar(string id)
    {
        if (!int.TryParse(id, out int identificador) ||
            identificador < 1)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El identificador no es válido."
            );
        }

        Solicitud? existente =
            await servicio.BuscarAsync(identificador);

        if (existente == null)
        {
            return ResponderError(
                404,
                "SOLICITUD_NO_ENCONTRADA",
                "No se encontró la solicitud."
            );
        }

        if (existente.UsuarioId != UsuarioId())
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "No puede cancelar una solicitud de otro usuario."
            );
        }

        if (existente.Estado != "pendiente")
        {
            return ResponderError(
                409,
                "SOLICITUD_NO_CANCELABLE",
                "Solo puede cancelar solicitudes pendientes."
            );
        }

        SolicitudDto solicitud =
            await servicio.CancelarAsync(existente);

        return Ok(new
        {
            mensaje = "Solicitud cancelada correctamente.",
            solicitud
        });
    }

    // Aceptar o rechazar una solicitud.
    [HttpPatch("{id}/revisar")]
    public async Task<ActionResult> Revisar(
        string id,
        RevisionSolicitudDto datos)
    {
        if (!int.TryParse(id, out int identificador) ||
            identificador < 1)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El identificador no es válido."
            );
        }

        if (datos.Decision != "aceptada" &&
            datos.Decision != "rechazada")
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "La decisión debe ser aceptada o rechazada."
            );
        }

        Solicitud? existente =
            await servicio.BuscarAsync(identificador);

        if (existente == null)
        {
            return ResponderError(
                404,
                "SOLICITUD_NO_ENCONTRADA",
                "No se encontró la solicitud."
            );
        }

        Iniciativa? iniciativa =
            await servicio.BuscarIniciativaAsync(
                existente.IniciativaId);

        if (iniciativa == null)
        {
            return ResponderError(
                404,
                "INICIATIVA_NO_ENCONTRADA",
                "No se encontró la iniciativa."
            );
        }

        if (iniciativa.PropietarioId != UsuarioId())
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "Solo el propietario puede revisar las solicitudes."
            );
        }

        if (existente.Estado != "pendiente")
        {
            return ResponderError(
                409,
                "SOLICITUD_NO_EDITABLE",
                "Solo puede revisar solicitudes pendientes."
            );
        }

        if (iniciativa.Estado != "abierta")
        {
            return ResponderError(
                409,
                "INICIATIVA_NO_DISPONIBLE",
                "La iniciativa no está disponible."
            );
        }

        SolicitudDto solicitud =
            await servicio.RevisarAsync(
                existente,
                iniciativa,
                datos.Decision
            );

        return Ok(new
        {
            mensaje = "Solicitud revisada correctamente.",
            solicitud
        });
    }
}