namespace servidor_dotnet.Dtos;

// Información de un proyecto.
public record ProyectoDto(
    string Id,
    string IniciativaId,
    string Nombre,
    string Descripcion,
    string Objetivo,
    DateOnly FechaInicio,
    string PropietarioId,
    List<string> Miembros,
    string Estado,
    string? RepositorioGitHub,
    DateTime FechaCreacion
);