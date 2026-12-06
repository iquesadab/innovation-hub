using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;
using servidor_dotnet.Servicios;

namespace servidor_dotnet.Controllers;

[ApiController]
[Authorize]
[Route("api/initiatives")]
public class IniciativasController : ControllerBase
{
    private IniciativasServicio servicio;

    public IniciativasController(IniciativasServicio servicio)
    {
        this.servicio = servicio;
    }

    // Obtener el identificador del usuario autenticado.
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

    // Consultar el catálogo de iniciativas.
    [HttpGet]
    public async Task<ActionResult> Listar(
        [FromQuery] string? type,
        [FromQuery] string? category,
        [FromQuery] string? skill,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        string tipo = type ?? "";
        string categoria = category ?? "";
        string competencia = skill ?? "";
        string busqueda = q ?? "";

        if (page < 1 || size < 1 || size > 50 ||
            ((long)page - 1) * size > 100000)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "La paginación no es válida."
            );
        }

        if (tipo.Length > 100 ||
            categoria.Length > 100 ||
            competencia.Length > 100 ||
            busqueda.Length > 100)
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "Los filtros no son válidos."
            );
        }

        string[] tipos = ["idea", "necesidad", "reto"];

        if (tipo != "" && !tipos.Contains(tipo))
        {
            return ResponderError(
                400,
                "DATOS_INVALIDOS",
                "El tipo de iniciativa no es válido."
            );
        }

        CatalogoDto resultado = await servicio.ListarAsync(
            UsuarioId(),
            tipo,
            categoria,
            competencia,
            busqueda,
            page,
            size
        );

        return Ok(resultado);
    }

    // Consultar el detalle de una iniciativa.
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

        int usuarioId = UsuarioId();

        Iniciativa? existente =
            await servicio.BuscarAsync(identificador);

        if (existente == null ||
            (existente.Visibilidad == "privada" &&
             existente.PropietarioId != usuarioId))
        {
            return ResponderError(
                404,
                "INICIATIVA_NO_ENCONTRADA",
                "No se encontró la iniciativa."
            );
        }

        if (existente.Visibilidad == "institucional" &&
            existente.PropietarioId != usuarioId)
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "No tiene acceso a esta iniciativa."
            );
        }

        IniciativaDto? iniciativa =
            await servicio.ConsultarAsync(
                identificador, usuarioId);

        return Ok(new { iniciativa });
    }

    // Publicar una iniciativa.
    [HttpPost]
    public async Task<ActionResult> Crear(
        IniciativaEntradaDto datos)
    {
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

        IniciativaDto iniciativa =
            await servicio.CrearAsync(datos, UsuarioId());

        return StatusCode(201, new
        {
            mensaje = "Iniciativa creada correctamente.",
            iniciativa
        });
    }

    // Modificar una iniciativa.
    [HttpPut("{id}")]
    public async Task<ActionResult> Modificar(
        string id,
        IniciativaEntradaDto datos)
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

        Iniciativa? existente =
            await servicio.BuscarAsync(identificador);

        if (existente == null)
        {
            return ResponderError(
                404,
                "INICIATIVA_NO_ENCONTRADA",
                "No se encontró la iniciativa."
            );
        }

        int usuarioId = UsuarioId();

        if (existente.PropietarioId != usuarioId)
        {
            return ResponderError(
                403,
                "ACCESO_DENEGADO",
                "Solo el propietario puede modificar esta iniciativa."
            );
        }

        if (existente.Estado != "abierta")
        {
            return ResponderError(
                409,
                "ESTADO_NO_PERMITIDO",
                "No puede modificar esta iniciativa."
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

        IniciativaDto iniciativa =
            await servicio.ModificarAsync(
                existente, datos, usuarioId);

        return Ok(new
        {
            mensaje = "Iniciativa actualizada correctamente.",
            iniciativa
        });
    }

    // Archivar una iniciativa.
    [HttpDelete("{id}")]
    public async Task<ActionResult> Eliminar(string id)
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

        Iniciativa? iniciativa =
            await servicio.BuscarAsync(identificador);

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
                "Solo el propietario puede eliminar esta iniciativa."
            );
        }

        if (iniciativa.Estado != "abierta")
        {
            return ResponderError(
                409,
                "ESTADO_NO_PERMITIDO",
                "No puede eliminar esta iniciativa."
            );
        }

        await servicio.ArchivarAsync(iniciativa);

        return Ok(new
        {
            mensaje = "La iniciativa fue archivada."
        });
    }

    // Consultar los integrantes de una iniciativa.
    [HttpGet("{id}/miembros")]
    public async Task<ActionResult> ListarMiembros(string id)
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

        Iniciativa? iniciativa =
            await servicio.BuscarAsync(identificador);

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
                "Solo el propietario puede consultar los integrantes."
            );
        }

        List<string> miembros =
            await servicio.ListarMiembrosAsync(identificador);

        return Ok(new { miembros });
    }
}