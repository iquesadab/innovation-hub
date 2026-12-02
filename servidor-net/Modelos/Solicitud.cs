namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Solicitudes de la base de datos
public class Solicitud
{
    // Identificador único de la solicitud
    public int Id { get; set; }

    // Llaves foráneas de la iniciativa y del usuario
    public int IniciativaId { get; set; }
    public int UsuarioId { get; set; }

    // Datos obligatorios de la solicitud
    public string Motivo { get; set; } = string.Empty;
    public string Disponibilidad { get; set; } = string.Empty;

    // Datos opcionales
    public string? Experiencia { get; set; }

    // Estado inicial de la solicitud
    public string Estado { get; set; } = "pendiente";

    // Fechas de creación y modificación
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }

    // Propiedades de navegación
    public Iniciativa Iniciativa { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public List<Competencia> Competencias { get; set; } = [];
}