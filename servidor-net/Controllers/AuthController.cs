using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using servidor_dotnet.Dtos;
using servidor_dotnet.Servicios;

namespace servidor_dotnet.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private AuthServicio servicio;

    public AuthController(AuthServicio servicio)
    {
        this.servicio = servicio;
    }

    // Registrar un usuario.
    [HttpPost("register")]
    public async Task<ActionResult> Registrar(RegistroDto datos)
    {
        List<string> errores =
            await servicio.ValidarRegistroAsync(datos);

        if (errores.Count > 0)
        {
            return BadRequest(new RespuestaErrorDto(
                new ErrorDto(
                    "DATOS_INVALIDOS",
                    string.Join(" ", errores)
                )
            ));
        }

        if (await servicio.CorreoExisteAsync(datos.Correo!))
        {
            return Conflict(new RespuestaErrorDto(
                new ErrorDto(
                    "CORREO_DUPLICADO",
                    "Ya existe un usuario con ese correo."
                )
            ));
        }

        try
        {
            UsuarioDto usuario = await servicio.RegistrarAsync(datos);

            return StatusCode(201, new
            {
                mensaje = "Usuario registrado correctamente.",
                usuario
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql &&
                  (sql.Number == 2601 || sql.Number == 2627))
        {
            return Conflict(new RespuestaErrorDto(
                new ErrorDto(
                    "CORREO_DUPLICADO",
                    "Ya existe un usuario con ese correo."
                )
            ));
        }
    }

    // Iniciar sesión.
    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDto datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Correo) ||
            string.IsNullOrEmpty(datos.Contrasena))
        {
            return BadRequest(new RespuestaErrorDto(
                new ErrorDto(
                    "DATOS_INVALIDOS",
                    "Debe ingresar el correo y la contraseña."
                )
            ));
        }

        TokenDto? resultado =
            await servicio.IniciarSesionAsync(datos);

        if (resultado == null)
        {
            return Unauthorized(new RespuestaErrorDto(
                new ErrorDto(
                    "CREDENCIALES_INVALIDAS",
                    "Correo o contraseña incorrectos."
                )
            ));
        }

        return Ok(new
        {
            mensaje = "Inicio de sesión correcto.",
            token = resultado.Token,
            usuario = resultado.Usuario
        });
    }

    // Consultar el perfil del usuario autenticado.
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult> ConsultarPerfil()
    {
        string? identificador = User.FindFirst("sub")?.Value;

        if (!int.TryParse(identificador, out int id))
        {
            return Unauthorized(new RespuestaErrorDto(
                new ErrorDto(
                    "NO_AUTENTICADO",
                    "El usuario no está autenticado."
                )
            ));
        }

        UsuarioDto? usuario =
            await servicio.ObtenerPerfilAsync(id);

        if (usuario == null)
        {
            return NotFound(new RespuestaErrorDto(
                new ErrorDto(
                    "USUARIO_NO_ENCONTRADO",
                    "No se encontró el usuario."
                )
            ));
        }

        return Ok(new { usuario });
    }
}