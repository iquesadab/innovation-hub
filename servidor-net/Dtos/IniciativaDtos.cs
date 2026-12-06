using System.Text.Json.Serialization;

namespace servidor_dotnet.Dtos;

// Datos para crear o modificar una iniciativa.
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record IniciativaEntradaDto(
    string? Titulo,
    string? Tipo,
    string? Categoria,
    string? Resumen,
    string? Descripcion,
    string? Problema,
    string? Beneficiarios,
    List<string>? Competencias,
    int? MiembrosEstimados,
    string? Visibilidad,
    List<string>? Etiquetas
);

// Información de una iniciativa.
public record IniciativaDto(
    string Id,
    string Titulo,
    string Tipo,
    string Categoria,
    string Resumen,
    string PropietarioId,
    string Visibilidad,
    string Estado,
    DateTime FechaCreacion,
    DateTime FechaModificacion,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Descripcion,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Problema,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Beneficiarios,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    List<string>? Competencias,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    int? MiembrosEstimados,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    List<string>? Miembros,

    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    List<string>? Etiquetas
);

// Resultado del catálogo con paginación.
public record CatalogoDto(
    List<IniciativaDto> Iniciativas,
    int Total,
    int Pagina,
    int Limite
);