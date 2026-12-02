namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Competencias de la base de datos
public class Competencia
{
    // Identificador y nombre de la competencia
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Propiedades de navegación
    public List<UsuarioCompetencia> Usuarios { get; set; } = [];
    public List<Iniciativa> Iniciativas { get; set; } = [];
    public List<Solicitud> Solicitudes { get; set; } = [];
}