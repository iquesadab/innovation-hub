namespace servidor_dotnet.Dtos;

// Datos para registrar un usuario.
public record RegistroDto(
    string? Nombre,
    string? Correo,
    string? Contrasena,
    string? Carrera,
    List<string>? Competencias,
    string? Disponibilidad
);

// Datos para iniciar sesión.
public record LoginDto(
    string? Correo,
    string? Contrasena
);

// Información pública del usuario.
public record UsuarioDto(
    string Id,
    string Nombre,
    string Correo,
    string? Carrera,
    List<string> Competencias,
    string? Disponibilidad
);

// Respuesta del inicio de sesión.
public record TokenDto(
    string Token,
    UsuarioDto Usuario
);

// Formato de errores de la API.
public record ErrorDto(string Codigo, string Mensaje);

public record RespuestaErrorDto(ErrorDto Error);