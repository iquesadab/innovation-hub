namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Proyectos de la base de datos
public class Proyecto
{
    // Identificador único del proyecto
    public int Id { get; set; }

    // Llaves foráneas de la iniciativa y del propietario
    public int IniciativaId { get; set; }
    public int PropietarioId { get; set; }

    // Información general del proyecto
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;

    // Fecha de inicio y estado del proyecto
    public DateOnly FechaInicio { get; set; }
    public string Estado { get; set; } = "planificacion";

    // Enlace opcional al repositorio de GitHub
    public string? RepositorioUrl { get; set; }

    // Fecha y hora de creación del proyecto
    public DateTime FechaCreacion { get; set; }

    // Propiedades de navegación
    public Iniciativa Iniciativa { get; set; } = null!;
    public Usuario Propietario { get; set; } = null!;
    public List<Usuario> Miembros { get; set; } = [];
}