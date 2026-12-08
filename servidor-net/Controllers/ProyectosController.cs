using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using servidor_dotnet.Dtos;
using servidor_dotnet.Servicios;

namespace servidor_dotnet.Controllers;

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProyectosController : ControllerBase
{
    private ProyectosServicio servicio;

    public ProyectosController(ProyectosServicio servicio)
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

    // Consultar mis proyectos.
    [HttpGet]
    public async Task<ActionResult> Listar()
    {
        List<ProyectoDto> proyectos =
            await servicio.ListarAsync(UsuarioId());

        return Ok(new { proyectos });
    }

    // Consultar el detalle de un proyecto.
    [HttpGet("{id}")]
    public async Task<ActionResult> Consultar(string id)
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

        if (!await servicio.ExisteAsync(identificador))
        {
            return ResponderError(
                404,
                "PROYECTO_NO_ENCONTRADO",
                "No se encontró el proyecto."
            );
        }

        ProyectoDto? proyecto =
            await servicio.ConsultarAsync(
                identificador, UsuarioId());

        if (proyecto == null)
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "No tiene acceso a este proyecto."
            );
        }

        return Ok(new { proyecto });
    }
}