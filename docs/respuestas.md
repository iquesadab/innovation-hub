# Documento de respuestas — Entrega final

**Proyecto:** Innovation Hub  
**Estudiante:** Ivannia Quesada Bogantes  
**Curso:** SOFT-12 — Programación Web Avanzada  
**Sección:** SCV2  

## Pregunta 1. Arquitectura

Para explicar la arquitectura de mi proyecto voy a utilizar como ejemplo
la creación de una solicitud de participación.

Cuando un usuario completa el formulario desde React, se envía una
petición POST a la siguiente ruta:

`/api/solicitudes/iniciativas/{iniciativaId}`

### Controlador

**Archivo:** `servidor-net/Controllers/SolicitudesController.cs`

```csharp
[HttpPost("iniciativas/{iniciativaId}")]
public async Task<ActionResult> Crear(
    string iniciativaId,
    SolicitudEntradaDto datos)
```

El controlador es el encargado de recibir la petición. En este caso
recibe el identificador de la iniciativa y los datos que el usuario
ingresó en el formulario.

Antes de crear la solicitud, se comprueba que la iniciativa exista,
que esté abierta, que el usuario no sea el propietario y que no tenga
otra solicitud pendiente.

También se llama al servicio para validar los datos recibidos.

### DTO de entrada

**Archivo:** `servidor-net/Dtos/SolicitudDtos.cs`

```csharp
public record SolicitudEntradaDto(
    string? Motivo,
    string? Experiencia,
    string? Disponibilidad,
    List<string>? Competencias
);
```

Este DTO indica cuáles son los datos que debe recibir el servidor
desde el formulario de solicitud.

### Servicio

**Archivo:** `servidor-net/Servicios/SolicitudesServicio.cs`

```csharp
public async Task<SolicitudDto> CrearAsync(
    int iniciativaId,
    int usuarioId,
    SolicitudEntradaDto datos)
{
    Solicitud nueva = new Solicitud
    {
        IniciativaId = iniciativaId,
        UsuarioId = usuarioId,
        Estado = "pendiente",
        FechaCreacion = DateTime.Now
    };

    AsignarDatos(nueva, datos);

    await AsignarCompetenciasAsync(
        nueva, datos.Competencias);

    contexto.Solicitudes.Add(nueva);

    await contexto.SaveChangesAsync();

    return (await ConsultarAsync(nueva.Id))!;
}
```

El servicio se encarga de crear la solicitud, asignarle los datos,
relacionarla con las competencias seleccionadas y guardarla en la
base de datos.

### DbContext

**Archivo:** `servidor-net/Datos/InnovationHubContext.cs`

```csharp
public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
```

El DbContext permite trabajar con la tabla Solicitudes desde el
código de C#, sin tener que escribir directamente una consulta SQL
para cada operación.

### Respuesta del controlador

**Archivo:** `servidor-net/Controllers/SolicitudesController.cs`

```csharp
SolicitudDto solicitud =
    await servicio.CrearAsync(id, usuarioId, datos);

return StatusCode(201, new
{
    mensaje = "Solicitud creada correctamente.",
    solicitud
});
```

Una vez guardada la información, el servicio devuelve un DTO al
controlador y este responde con un código 201, indicando que la
solicitud fue creada correctamente.

Finalmente, React recibe la respuesta y puede mostrar el mensaje
correspondiente al usuario.

Esta separación me permite mantener el código más organizado,
ya que cada parte tiene una responsabilidad diferente.

---

## Pregunta 2. Entity Framework

Para explicar el funcionamiento de Entity Framework Core voy a
utilizar la relación entre las iniciativas y las solicitudes de
participación.

Una iniciativa puede recibir muchas solicitudes, pero cada solicitud
pertenece a una sola iniciativa. Por lo tanto, es una relación de
uno a muchos.

### Relación en SQL Server

**Archivo:** `servidor-net/sql/01_crear_base_datos.sql`

```sql
ALTER TABLE [dbo].[Solicitudes]  WITH CHECK ADD  CONSTRAINT [FK_Solicitudes_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
```

En este fragmento se crea la llave foránea que relaciona la tabla
Solicitudes con la tabla Iniciativas.

Esto permite evitar que se guarde una solicitud relacionada con
una iniciativa que no existe.

### Representación en la entidad

**Archivo:** `servidor-net/Modelos/Solicitud.cs`

```csharp
public int IniciativaId { get; set; }

public Iniciativa Iniciativa { get; set; } = null!;
```

La propiedad IniciativaId guarda el identificador de la iniciativa,
mientras que la propiedad Iniciativa permite acceder al objeto
relacionado desde C#.

### Configuración en el DbContext

**Archivo:** `servidor-net/Datos/InnovationHubContext.cs`

```csharp
entity.HasOne(s => s.Iniciativa)
    .WithMany(i => i.Solicitudes)
    .HasForeignKey(s => s.IniciativaId)
    .OnDelete(DeleteBehavior.NoAction);
```

Con esta configuración le indico a Entity Framework que una
solicitud pertenece a una iniciativa y que una iniciativa puede
tener muchas solicitudes.

También se indica cuál es la llave foránea y que no se deben
eliminar automáticamente las solicitudes al eliminar una iniciativa.

### Consulta con Entity Framework

**Archivo:** `servidor-net/Servicios/SolicitudesServicio.cs`

```csharp
public async Task<List<SolicitudDto>> ListarPorIniciativaAsync(
    int iniciativaId,
    string estado)
{
    IQueryable<Solicitud> consulta = contexto.Solicitudes
        .Where(s => s.IniciativaId == iniciativaId);

    if (!string.IsNullOrWhiteSpace(estado))
    {
        consulta = consulta.Where(s => s.Estado == estado);
    }

    consulta = consulta
        .OrderByDescending(s => s.FechaCreacion);

    return await PrepararConsulta(consulta)
        .ToListAsync();
}
```

Este método permite consultar las solicitudes de una iniciativa
y, si se indica un estado, también permite filtrarlas por ese dato.

Entity Framework convierte estas instrucciones en una consulta SQL.

Una representación simplificada de la consulta sería:

```sql
SELECT *
FROM Solicitudes
WHERE IniciativaId = @iniciativaId
  AND Estado = @estado
ORDER BY FechaCreacion DESC;
```

La condición del estado solamente se agrega cuando se recibe ese
filtro. La consulta real también obtiene los datos necesarios para
el DTO y las competencias relacionadas.

La consulta no se ejecuta al utilizar Where u OrderByDescending,
sino cuando se llama a ToListAsync.

### Modificación de datos

**Archivo:** `servidor-net/Servicios/SolicitudesServicio.cs`

```csharp
public async Task<SolicitudDto> CancelarAsync(
    Solicitud solicitud)
{
    solicitud.Estado = "cancelada";
    solicitud.FechaModificacion = DateTime.Now;

    await contexto.SaveChangesAsync();

    return (await ConsultarAsync(solicitud.Id))!;
}
```

En este caso se modifica el estado de una solicitud y su fecha
de modificación.

Como la solicitud fue consultada anteriormente mediante FindAsync,
Entity Framework mantiene un seguimiento de ese objeto.

Cuando se llama a SaveChangesAsync, Entity Framework reconoce
las propiedades que cambiaron y genera la instrucción UPDATE
necesaria para guardar los cambios en SQL Server.

Esto evita que tenga que escribir manualmente la consulta de
actualización.

---

## Pregunta 3. DTO

En mi proyecto utilicé DTO para separar la información que recibe
y devuelve la API de las entidades que representan las tablas
de la base de datos.

Para este ejemplo voy a utilizar nuevamente la creación de una
solicitud de participación.

### Entidad Solicitud

**Archivo:** `servidor-net/Modelos/Solicitud.cs`

```csharp
public class Solicitud
{
    public int Id { get; set; }

    public int IniciativaId { get; set; }
    public int UsuarioId { get; set; }

    public string Motivo { get; set; } = string.Empty;
    public string Disponibilidad { get; set; } = string.Empty;

    public string? Experiencia { get; set; }

    public string Estado { get; set; } = "pendiente";

    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }

    public Iniciativa Iniciativa { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
    public List<Competencia> Competencias { get; set; } = [];
}
```

Esta entidad representa la información de una solicitud en la
base de datos, incluyendo sus identificadores, fechas, estado
y relaciones con otras entidades.

### DTO de entrada

**Archivo:** `servidor-net/Dtos/SolicitudDtos.cs`

```csharp
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record SolicitudEntradaDto(
    string? Motivo,
    string? Experiencia,
    string? Disponibilidad,
    List<string>? Competencias
);
```

El DTO de entrada solamente contiene los datos que el usuario
puede ingresar desde el formulario.

No incluye el identificador del usuario, el estado ni las fechas,
porque esos datos son asignados por el servidor.

El identificador del usuario se obtiene del token y el identificador
de la iniciativa se recibe desde la ruta.

Además, se utiliza JsonUnmappedMemberHandling para rechazar
propiedades que no están definidas en el DTO.

### DTO de salida

**Archivo:** `servidor-net/Dtos/SolicitudDtos.cs`

```csharp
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
```

El DTO de salida contiene la información que necesita React
para mostrar una solicitud.

A diferencia del DTO de entrada, este sí incluye los identificadores,
el estado y las fechas.

Los identificadores se devuelven como texto para mantener el formato
que utilizaba el servidor anterior.

### Conversión de la entidad al DTO

**Archivo:** `servidor-net/Servicios/SolicitudesServicio.cs`

```csharp
private IQueryable<SolicitudDto> PrepararConsulta(
    IQueryable<Solicitud> consulta)
{
    return consulta.Select(s => new SolicitudDto(
        s.Id.ToString(),
        s.IniciativaId.ToString(),
        s.UsuarioId.ToString(),
        s.Motivo,
        s.Experiencia ?? "",
        s.Disponibilidad,
        s.Competencias
            .Select(c => c.Nombre)
            .ToList(),
        s.Estado,
        s.FechaCreacion,
        s.FechaModificacion
    ));
}
```

La conversión se realiza en el servicio utilizando Select.

De esta manera puedo seleccionar los datos necesarios y devolver
los nombres de las competencias en lugar de devolver los objetos
completos.

Si devolviera directamente la entidad, podría enviar información
que React no necesita, incluyendo los objetos relacionados con
la iniciativa y el usuario.

También podría generar problemas con las referencias entre
entidades y cambiar el formato de respuesta que espera React.

Por eso considero importante utilizar DTO, tanto para controlar
los datos recibidos como los datos que devuelve el servidor.

---

## Pregunta 4. Records

En mi proyecto utilicé records principalmente para representar
los DTO de entrada y de salida.

### Primer ejemplo

**Archivo:** `servidor-net/Dtos/SolicitudDtos.cs`

```csharp
public record SolicitudEntradaDto(
    string? Motivo,
    string? Experiencia,
    string? Disponibilidad,
    List<string>? Competencias
);
```

Este record representa los datos que recibe el servidor cuando
un usuario crea o modifica una solicitud.

### Segundo ejemplo

**Archivo:** `servidor-net/Dtos/SolicitudDtos.cs`

```csharp
public record RevisionSolicitudDto(
    string? Decision
);
```

Este record se utiliza cuando el propietario de una iniciativa
acepta o rechaza una solicitud de participación.

Decidí utilizar records porque en estos casos solamente necesito
transportar información entre las diferentes partes del sistema.

No necesito crear clases con muchas propiedades, constructores
y métodos para realizar estas operaciones.

Una característica de los records posicionales que utilicé
es que sus propiedades se asignan al momento de crear el objeto
y no se pueden reasignar directamente después de su creación.

A esto se le conoce como inmutabilidad.

Sin embargo, si una propiedad contiene una lista, como sucede
con Competencias, los elementos de esa lista sí pueden cambiar.
Por lo tanto, esto no significa que todo su contenido sea
completamente inmutable.

Al declarar un record de esta manera, el compilador genera
automáticamente:

- El constructor que recibe los datos.
- Las propiedades correspondientes.
- La comparación de objetos por sus valores.
- El método ToString.
- El método Deconstruct.

Esto permite escribir menos código para representar los datos.

### Diferencia con las entidades

Las entidades de mi proyecto se declararon como clases.

Por ejemplo:

**Archivo:** `servidor-net/Modelos/Solicitud.cs`

```csharp
public string Estado { get; set; } = "pendiente";

public DateTime FechaCreacion { get; set; }
public DateTime FechaModificacion { get; set; }
```

En este caso necesito que las propiedades puedan modificarse,
ya que una solicitud puede cambiar de estado durante su ciclo
de vida.

Además, Entity Framework necesita identificar y dar seguimiento
a cada instancia de una entidad para guardar sus cambios.

Los records utilizan igualdad por valores, mientras que las
entidades representan objetos con una identidad propia.

Por esta razón utilicé clases para las entidades y records
para los DTO.

---

## Pregunta 5. Comparación de los dos servidores y de las dos bases de datos

Durante el Avance 2 trabajé con Node.js, Express y MongoDB,
mientras que en la entrega final utilicé ASP.NET Core,
Entity Framework Core y SQL Server.

Para realizar la comparación voy a utilizar la misma operación
en ambos servidores: crear una solicitud de participación.

### Servidor Express con MongoDB

**Archivo:** `servidor-js/models/solicitudes.model.js`

```javascript
async function crearSolicitud(datos) {

    const resultado = await obtenerColeccion().insertOne(datos);

    return resultado.insertedId.toString();
}
```

En el servidor anterior utilizaba insertOne para guardar
directamente un documento en la colección de solicitudes.

MongoDB generaba el identificador del documento y posteriormente
se convertía a texto para devolverlo al servicio.

También era necesario manejar manualmente la conversión de los
identificadores de MongoDB cuando se realizaban otras operaciones.

Por ejemplo, en el mismo archivo:

```javascript
function convertirId(id) {
    return new ObjectId(id);
}
```

### Servidor ASP.NET Core con Entity Framework

**Archivo:** `servidor-net/Servicios/SolicitudesServicio.cs`

```csharp
public async Task<SolicitudDto> CrearAsync(
    int iniciativaId,
    int usuarioId,
    SolicitudEntradaDto datos)
{
    Solicitud nueva = new Solicitud
    {
        IniciativaId = iniciativaId,
        UsuarioId = usuarioId,
        Estado = "pendiente",
        FechaCreacion = DateTime.Now
    };

    AsignarDatos(nueva, datos);

    await AsignarCompetenciasAsync(
        nueva, datos.Competencias);

    contexto.Solicitudes.Add(nueva);

    await contexto.SaveChangesAsync();

    return (await ConsultarAsync(nueva.Id))!;
}
```

En el nuevo servidor primero creo un objeto de tipo Solicitud,
le asigno sus datos y lo agrego al contexto.

Entity Framework se encarga de generar las instrucciones SQL
necesarias para guardar la solicitud y sus relaciones.

Una diferencia que encontré es que con Express tenía que manejar
manualmente aspectos como los tipos de datos recibidos y la
conversión de los identificadores de MongoDB.

Con ASP.NET Core puedo utilizar DTO con tipos definidos y Entity
Framework se encarga de convertir las operaciones realizadas
sobre los objetos en instrucciones SQL.

Sin embargo, en ambos servidores fue necesario implementar las
validaciones y las reglas propias de Innovation Hub.

### Comparación de las relaciones

En MongoDB las solicitudes guardaban los identificadores de la
iniciativa y del usuario como referencias a otros documentos.

Las competencias se almacenaban directamente como una lista
de textos dentro de la solicitud.

Esto se puede observar en el siguiente fragmento.

**Archivo:** `servidor-js/services/solicitudes.service.js`

```javascript
resultado.competencias = competencias.map(valor => valor.trim());
```

En SQL Server las competencias se guardan en una tabla
independiente y se relacionan con las solicitudes mediante
la tabla intermedia SolicitudCompetencias.

**Archivo:** `servidor-net/Modelos/Solicitud.cs`

```csharp
public List<Competencia> Competencias { get; set; } = [];
```

**Archivo:** `servidor-net/Datos/InnovationHubContext.cs`

```csharp
modelBuilder.Entity<Solicitud>()
    .HasMany(s => s.Competencias)
    .WithMany(c => c.Solicitudes)
```

Esta relación permite que una solicitud tenga varias competencias
y que una misma competencia pueda estar relacionada con diferentes
solicitudes.

### Ventajas y desventajas de cada base de datos

Con MongoDB tenía mayor flexibilidad para guardar la información,
ya que podía almacenar listas directamente dentro de los documentos
sin tener que crear tablas intermedias.

Esto facilitaba algunas operaciones, pero también requería tener
más cuidado desde el código para mantener la información relacionada
de manera correcta.

Con SQL Server gané una estructura más organizada, con llaves
primarias, llaves foráneas y restricciones que ayudan a mantener
la integridad de los datos.

También puedo reutilizar las competencias sin tener que guardar
su nombre repetidamente en cada solicitud.

Por otra parte, perdí parte de la flexibilidad que tenía con
MongoDB, ya que en SQL Server es necesario definir las tablas,
sus columnas y relaciones antes de guardar la información.

En conclusión, considero que ambos sistemas tienen ventajas.
Para Innovation Hub, SQL Server me permite tener un mayor control
sobre las relaciones entre usuarios, iniciativas, solicitudes
y competencias.

Entity Framework también facilita el trabajo con estas relaciones
desde C#, aunque fue necesario dedicar más tiempo a configurar
las entidades y el DbContext.