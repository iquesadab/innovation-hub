namespace servidor_dotnet.Modelos;

public class IniciativaEtiqueta
{
    public int IniciativaId { get; set; }
    public int EtiquetaId { get; set; }

    // Propiedades de navegación.
    public Iniciativa Iniciativa { get; set; } = null!;
    public Etiqueta Etiqueta { get; set; } = null!;
}