namespace servidor_dotnet.Modelos;

// Entidad intermedia que relaciona iniciativas con sus miembros
public class IniciativaMiembro
{
    // Identificadores de la iniciativa y del usuario
    public int IniciativaId { get; set; }
    public int UsuarioId { get; set; }

    // Rol opcional del miembro dentro de la iniciativa
    public string? Rol { get; set; }

    // Fecha de incorporación y estado del miembro
    public DateTime FechaIncorporacion { get; set; }
    public string Estado { get; set; } = "activo";

    // Propiedades de navegación
    public Iniciativa Iniciativa { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}