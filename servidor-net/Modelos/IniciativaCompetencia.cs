namespace servidor_dotnet.Modelos;

public class IniciativaCompetencia
{
    public int IniciativaId { get; set; }
    public int CompetenciaId { get; set; }

    // Propiedades de navegación.
    public Iniciativa Iniciativa { get; set; } = null!;
    public Competencia Competencia { get; set; } = null!;
}