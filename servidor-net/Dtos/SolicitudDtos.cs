using System.Text.Json.Serialization;

namespace servidor_dotnet.Dtos;

// Datos para crear o modificar una solicitud.
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record SolicitudEntradaDto(
    string? Motivo,
    string? Experiencia,
    string? Disponibilidad,
    List<string>? Competencias
);

// Información de una solicitud.
public record SolicitudDto(
    string Id,
    string IniciativaId,
    string UsuarioId,
    string Motivo,
    string Experiencia,
    string Disponibilidad,
    List<string> Competencias,
    string Estado,
    DateTime FechaCreacion,
    DateTime FechaModificacion
);

// Decisión del propietario.
public record RevisionSolicitudDto(
    string? Decision
);