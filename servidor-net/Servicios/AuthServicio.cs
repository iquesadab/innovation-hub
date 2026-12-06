using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using servidor_dotnet.Datos;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Servicios;

public class AuthServicio
{
    private InnovationHubContext contexto;
    private IConfiguration configuracion;
    private PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

    public AuthServicio(
        InnovationHubContext contexto,
        IConfiguration configuracion)
    {
        this.contexto = contexto;
        this.configuracion = configuracion;
    }

    // Validar los datos del registro.
    public async Task<List<string>> ValidarRegistroAsync(RegistroDto datos)
    {
        List<string> errores = new List<string>();

        string nombre = datos.Nombre?.Trim() ?? "";
        string correo = datos.Correo?.Trim().ToLower() ?? "";
        string carrera = datos.Carrera?.Trim() ?? "";
        string disponibilidad = datos.Disponibilidad?.Trim() ?? "";

        if (nombre.Length < 3 || nombre.Length > 80)
        {
            errores.Add("El nombre debe tener entre 3 y 80 caracteres.");
        }

        if (correo.Length > 120 ||
            !Regex.IsMatch(correo, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
        {
            errores.Add("El correo electrónico no es válido.");
        }

        if (datos.Contrasena == null ||
            datos.Contrasena.Length < 8 ||
            datos.Contrasena.Length > 72)
        {
            errores.Add("La contraseña debe tener entre 8 y 72 caracteres.");
        }

        if (carrera.Length < 2 || carrera.Length > 100)
        {
            errores.Add("Revise la carrera ingresada.");
        }

        if (disponibilidad.Length < 2 || disponibilidad.Length > 100)
        {
            errores.Add("Revise la disponibilidad ingresada.");
        }

        if (datos.Competencias == null ||
            datos.Competencias.Count > 20)
        {
            errores.Add("Revise las competencias ingresadas.");
        }
        else
        {
            List<string> competencias = datos.Competencias
                .Select(c => c?.Trim() ?? "")
                .ToList();

            if (competencias.Any(c => c.Length < 2 || c.Length > 50))
            {
                errores.Add("Las competencias deben tener entre 2 y 50 caracteres.");
            }
            else if (competencias.Select(c => c.ToLower())
                .Distinct().Count() != competencias.Count)
            {
                errores.Add("No puede repetir competencias.");
            }
            else
            {
                List<string> nombres = competencias
                    .Select(c => c.ToLower())
                    .ToList();

                int cantidad = await contexto.Competencias
                    .CountAsync(c => nombres.Contains(c.Nombre.ToLower()));

                if (cantidad != nombres.Count)
                {
                    errores.Add("Una o más competencias no están disponibles.");
                }
            }
        }

        return errores;
    }

    // Comprobar si el correo ya está registrado.
    public async Task<bool> CorreoExisteAsync(string correo)
    {
        correo = correo.Trim().ToLower();

        return await contexto.Usuarios
            .AnyAsync(u => u.Correo == correo);
    }

    // Registrar el usuario y sus competencias.
    public async Task<UsuarioDto> RegistrarAsync(RegistroDto datos)
    {
        Usuario nuevo = new Usuario
        {
            Nombre = datos.Nombre!.Trim(),
            Correo = datos.Correo!.Trim().ToLower(),
            Carrera = datos.Carrera!.Trim(),
            Disponibilidad = datos.Disponibilidad!.Trim(),
            FechaCreacion = DateTime.Now
        };

        nuevo.ContrasenaHash = hasher.HashPassword(
            nuevo, datos.Contrasena!);

        List<string> nombres = datos.Competencias!
            .Select(c => c.Trim().ToLower())
            .ToList();

        List<Competencia> competencias = await contexto.Competencias
            .Where(c => nombres.Contains(c.Nombre.ToLower()))
            .ToListAsync();

        foreach (Competencia competencia in competencias)
        {
            nuevo.Competencias.Add(new UsuarioCompetencia
            {
                CompetenciaId = competencia.Id
            });
        }

        contexto.Usuarios.Add(nuevo);
        await contexto.SaveChangesAsync();

        return new UsuarioDto(
            nuevo.Id.ToString(),
            nuevo.Nombre,
            nuevo.Correo,
            nuevo.Carrera,
            competencias.Select(c => c.Nombre).ToList(),
            nuevo.Disponibilidad
        );
    }

    // Verificar las credenciales del usuario.
    public async Task<TokenDto?> IniciarSesionAsync(LoginDto datos)
    {
        string correo = datos.Correo!.Trim().ToLower();

        Usuario? usuario = await contexto.Usuarios
            .FirstOrDefaultAsync(u => u.Correo == correo);

        if (usuario == null)
        {
            return null;
        }

        PasswordVerificationResult resultado =
            hasher.VerifyHashedPassword(
                usuario,
                usuario.ContrasenaHash,
                datos.Contrasena!
            );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        UsuarioDto? perfil = await ObtenerPerfilAsync(usuario.Id);

        if (perfil == null)
        {
            return null;
        }

        string token = CrearToken(usuario);

        return new TokenDto(token, perfil);
    }

    // Consultar la información del perfil.
    public async Task<UsuarioDto?> ObtenerPerfilAsync(int id)
    {
        return await contexto.Usuarios
            .Where(u => u.Id == id)
            .Select(u => new UsuarioDto(
                u.Id.ToString(),
                u.Nombre,
                u.Correo,
                u.Carrera,
                u.Competencias
                    .Select(c => c.Competencia.Nombre)
                    .ToList(),
                u.Disponibilidad
            ))
            .FirstOrDefaultAsync();
    }

    // Crear el token de autenticación.
    private string CrearToken(Usuario usuario)
    {
        string clave = configuracion["Jwt:Clave"]!;

        SymmetricSecurityKey llave =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));

        SecurityTokenDescriptor descripcion =
            new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new List<Claim>
                {
                    new Claim("sub", usuario.Id.ToString()),
                    new Claim("id", usuario.Id.ToString()),
                    new Claim("name", usuario.Nombre),
                    new Claim("email", usuario.Correo)
                }),

                Expires = DateTime.UtcNow.AddHours(2),

                SigningCredentials = new SigningCredentials(
                    llave,
                    SecurityAlgorithms.HmacSha256
                )
            };

        return new JsonWebTokenHandler().CreateToken(descripcion);
    }
}