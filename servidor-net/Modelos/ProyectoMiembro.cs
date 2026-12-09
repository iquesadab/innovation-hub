namespace servidor_dotnet.Modelos;

public class ProyectoMiembro
{
    public int ProyectoId { get; set; }
    public int UsuarioId { get; set; }

    // Propiedades de navegación.
    public Proyecto Proyecto { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}