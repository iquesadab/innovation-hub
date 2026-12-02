namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Usuarios de la base de datos
public class Usuario
{
    // Identificador único del usuario
    public int Id { get; set; }

    // Datos personales y de acceso
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;

    // Datos opcionales del perfil
    public string? Carrera { get; set; }
    public string? Disponibilidad { get; set; }

    // Fecha de creación
    public DateTime FechaCreacion { get; set; }

    // Propiedades de navegación
    public List<Iniciativa> Iniciativas { get; set; } = [];
    public List<Solicitud> Solicitudes { get; set; } = [];
    public List<UsuarioCompetencia> Competencias { get; set; } = [];
    public List<IniciativaMiembro> Participaciones { get; set; } = [];
    public List<Proyecto> ProyectosPropios { get; set; } = [];
    public List<Proyecto> ProyectosMiembro { get; set; } = [];
}