namespace servidor_dotnet.Modelos;

public class SolicitudCompetencia
{
    public int SolicitudId { get; set; }
    public int CompetenciaId { get; set; }

    // Propiedades de navegación.
    public Solicitud Solicitud { get; set; } = null!;
    public Competencia Competencia { get; set; } = null!;
}