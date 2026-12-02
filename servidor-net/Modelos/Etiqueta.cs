namespace servidor_dotnet.Modelos;

// Entidad que representa la tabla Etiquetas de la base de datos
public class Etiqueta
{
    // Identificador y nombre de la etiqueta
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Propiedad de navegación
    public List<Iniciativa> Iniciativas { get; set; } = [];
}