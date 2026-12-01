namespace servidor_dotnet.Modelos;

// Entidad intermedia que relaciona usuarios con competencias
public class UsuarioCompetencia
{
    // Identificadores del usuario y de la competencia
    public int UsuarioId { get; set; }
    public int CompetenciaId { get; set; }

    // Nivel opcional de la competencia del usuario
    public string? Nivel { get; set; }

    // Propiedades de navegación
    public Usuario Usuario { get; set; } = null!;
    public Competencia Competencia { get; set; } = null!;
}