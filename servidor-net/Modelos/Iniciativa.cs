namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Iniciativas de la base de datos.
public class Iniciativa
{
    // Identificador único 
    public int Id { get; set; }

    // Llave foranea del propietario
    public int PropietarioId {get; set; }

    // Datos obligatorios
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Resumen { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Visibilidad { get; set; } = string.Empty;
    public string Estado { get; set; } = "abierta";
    
    // Datos opcionales
    public string? Problema { get; set; }
    public string? Beneficiarios { get; set; }
    public int? MiembrosEstimados { get; set; }

    // Fechas de creación y modificación
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }

    // Propiedades de navegación
    public Usuario Propietario { get; set; } = null!;
    public List<Competencia> Competencias { get; set; } = [];
    public List<Etiqueta> Etiquetas { get; set; } = [];
    public List<Solicitud> Solicitudes { get; set; } = [];
    public List<IniciativaMiembro> Miembros { get; set; } = [];
    public Proyecto? Proyecto { get; set; }
}