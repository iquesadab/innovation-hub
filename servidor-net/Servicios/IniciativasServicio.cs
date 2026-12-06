using Microsoft.EntityFrameworkCore;
using servidor_dotnet.Datos;
using servidor_dotnet.Dtos;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Servicios;

public class IniciativasServicio
{
    private InnovationHubContext contexto;

    public IniciativasServicio(InnovationHubContext contexto)
    {
        this.contexto = contexto;
    }

    // Validar los datos de la iniciativa.
    public async Task<List<string>> ValidarAsync(IniciativaEntradaDto datos)
    {
        List<string> errores = new List<string>();

        ValidarTexto(datos.Titulo, "título", 3, 150, errores);
        ValidarTexto(datos.Categoria, "categoría", 2, 100, errores);
        ValidarTexto(datos.Resumen, "resumen", 10, 500, errores);
        ValidarTexto(datos.Descripcion, "descripción", 10, 5000, errores);
        ValidarTexto(datos.Problema, "problema", 0, 3000, errores);
        ValidarTexto(datos.Beneficiarios, "beneficiarios", 0, 1000, errores);

        string[] tipos = ["idea", "necesidad", "reto"];

        if (!tipos.Contains(datos.Tipo))
        {
            errores.Add("El tipo de iniciativa no es válido.");
        }

        string[] visibilidades =
            ["publica", "institucional", "restringida", "privada"];

        if (!visibilidades.Contains(datos.Visibilidad))
        {
            errores.Add("La visibilidad no es válida.");
        }

        if (datos.MiembrosEstimados == null ||
            datos.MiembrosEstimados < 1 ||
            datos.MiembrosEstimados > 1000)
        {
            errores.Add("Revise la cantidad estimada de integrantes.");
        }

        ValidarLista(datos.Competencias, "competencias", errores);
        ValidarLista(datos.Etiquetas, "etiquetas", errores);

        if (errores.Count == 0)
        {
            List<string> nombres = (datos.Competencias ?? [])
                .Select(c => c.Trim().ToLower())
                .ToList();

            int cantidad = await contexto.Competencias
                .CountAsync(c => nombres.Contains(c.Nombre.ToLower()));

            if (cantidad != nombres.Count)
            {
                errores.Add("Una o más competencias no están disponibles.");
            }
        }

        return errores;
    }

    // Validar la longitud de los campos.
    private void ValidarTexto(
        string? valor,
        string campo,
        int minimo,
        int maximo,
        List<string> errores)
    {
        int longitud = (valor ?? "").Trim().Length;

        if (longitud < minimo || longitud > maximo)
        {
            errores.Add($"Revise el campo {campo}.");
        }
    }

    // Validar competencias y etiquetas.
    private void ValidarLista(
        List<string>? lista,
        string campo,
        List<string> errores)
    {
        if (lista == null)
        {
            return;
        }

        if (lista.Count > 20 ||
            lista.Any(v => v == null ||
                v.Trim().Length < 2 ||
                v.Trim().Length > 50))
        {
            errores.Add($"Revise el campo {campo}.");
            return;
        }

        if (lista.Select(v => v.Trim().ToLower())
            .Distinct().Count() != lista.Count)
        {
            errores.Add($"No puede repetir valores en {campo}.");
        }
    }

    // Preparar la información que puede consultar el usuario.
    private IQueryable<IniciativaDto> PrepararConsulta(
        IQueryable<Iniciativa> consulta,
        int usuarioId)
    {
        return consulta.Select(i => new IniciativaDto(
            i.Id.ToString(),
            i.Titulo,
            i.Tipo,
            i.Categoria,
            i.Resumen,
            i.PropietarioId.ToString(),
            i.Visibilidad,
            i.Estado,
            i.FechaCreacion,
            i.FechaModificacion,

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Descripcion,

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Problema ?? "",

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Beneficiarios ?? "",

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Competencias
                    .Select(c => c.Nombre)
                    .ToList(),

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.MiembrosEstimados,

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Miembros
                    .Where(m => m.Estado == "activo")
                    .Select(m => m.UsuarioId.ToString())
                    .ToList(),

            i.Visibilidad == "restringida" &&
                i.PropietarioId != usuarioId
                ? null : i.Etiquetas
                    .Select(e => e.Nombre)
                    .ToList()
        ));
    }

    // Consultar iniciativas con filtros y paginación.
    public async Task<CatalogoDto> ListarAsync(
        int usuarioId,
        string tipo,
        string categoria,
        string competencia,
        string busqueda,
        int pagina,
        int limite)
    {
        IQueryable<Iniciativa> consulta = contexto.Iniciativas
            .Where(i => i.Estado != "archivada" &&
                (i.Visibilidad == "publica" ||
                 i.Visibilidad == "restringida" ||
                 i.PropietarioId == usuarioId));

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            consulta = consulta.Where(i => i.Tipo == tipo);
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            consulta = consulta.Where(i =>
                EF.Functions.Collate(
                    i.Categoria, "Latin1_General_CI_AI") == categoria);
        }

        if (!string.IsNullOrWhiteSpace(competencia))
        {
            consulta = consulta.Where(i =>
                i.Competencias.Any(c =>
                    EF.Functions.Collate(
                        c.Nombre, "Latin1_General_CI_AI")
                        .Contains(competencia)));
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            consulta = consulta.Where(i =>
                EF.Functions.Collate(
                    i.Titulo, "Latin1_General_CI_AI")
                    .Contains(busqueda) ||

                EF.Functions.Collate(
                    i.Resumen, "Latin1_General_CI_AI")
                    .Contains(busqueda));
        }

        int total = await consulta.CountAsync();

        consulta = consulta
            .OrderByDescending(i => i.FechaCreacion)
            .ThenByDescending(i => i.Id)
            .Skip((pagina - 1) * limite)
            .Take(limite);

        List<IniciativaDto> iniciativas =
            await PrepararConsulta(consulta, usuarioId)
                .ToListAsync();

        return new CatalogoDto(
            iniciativas,
            total,
            pagina,
            limite
        );
    }

    // Buscar una iniciativa por su identificador.
    public async Task<Iniciativa?> BuscarAsync(int id)
    {
        return await contexto.Iniciativas.FindAsync(id);
    }

    // Consultar el detalle de una iniciativa.
    public async Task<IniciativaDto?> ConsultarAsync(
        int id,
        int usuarioId)
    {
        IQueryable<Iniciativa> consulta = contexto.Iniciativas
            .Where(i => i.Id == id &&
                (i.Visibilidad == "publica" ||
                 i.Visibilidad == "restringida" ||
                 i.PropietarioId == usuarioId));

        return await PrepararConsulta(consulta, usuarioId)
            .FirstOrDefaultAsync();
    }

    // Asignar los datos generales.
    private void AsignarDatos(
        Iniciativa iniciativa,
        IniciativaEntradaDto datos)
    {
        iniciativa.Titulo = datos.Titulo!.Trim();
        iniciativa.Tipo = datos.Tipo!;
        iniciativa.Categoria = datos.Categoria!.Trim();
        iniciativa.Resumen = datos.Resumen!.Trim();
        iniciativa.Descripcion = datos.Descripcion!.Trim();
        iniciativa.Problema = datos.Problema?.Trim() ?? "";
        iniciativa.Beneficiarios = datos.Beneficiarios?.Trim() ?? "";
        iniciativa.MiembrosEstimados = datos.MiembrosEstimados;
        iniciativa.Visibilidad = datos.Visibilidad!;
        iniciativa.FechaModificacion = DateTime.Now;
    }

    // Asignar las competencias seleccionadas.
    private async Task AsignarCompetenciasAsync(
        Iniciativa iniciativa,
        List<string>? competencias)
    {
        List<string> nombres = (competencias ?? [])
            .Select(c => c.Trim().ToLower())
            .ToList();

        List<Competencia> seleccionadas = await contexto.Competencias
            .Where(c => nombres.Contains(c.Nombre.ToLower()))
            .ToListAsync();

        iniciativa.Competencias.Clear();

        foreach (Competencia competencia in seleccionadas)
        {
            iniciativa.Competencias.Add(competencia);
        }
    }

    // Buscar o crear las etiquetas ingresadas.
    private async Task AsignarEtiquetasAsync(
        Iniciativa iniciativa,
        List<string>? etiquetas)
    {
        iniciativa.Etiquetas.Clear();

        foreach (string nombre in etiquetas ?? [])
        {
            string texto = nombre.Trim();
            string normalizado = texto.ToLower();

            Etiqueta? etiqueta = await contexto.Etiquetas
                .FirstOrDefaultAsync(e =>
                    e.Nombre.ToLower() == normalizado);

            if (etiqueta == null)
            {
                etiqueta = new Etiqueta
                {
                    Nombre = texto
                };

                contexto.Etiquetas.Add(etiqueta);
            }

            iniciativa.Etiquetas.Add(etiqueta);
        }
    }

    // Registrar una iniciativa nueva.
    public async Task<IniciativaDto> CrearAsync(
        IniciativaEntradaDto datos,
        int usuarioId)
    {
        Iniciativa nueva = new Iniciativa
        {
            PropietarioId = usuarioId,
            Estado = "abierta",
            FechaCreacion = DateTime.Now
        };

        AsignarDatos(nueva, datos);

        await AsignarCompetenciasAsync(nueva, datos.Competencias);
        await AsignarEtiquetasAsync(nueva, datos.Etiquetas);

        nueva.Miembros.Add(new IniciativaMiembro
        {
            UsuarioId = usuarioId,
            Rol = "Propietario",
            Estado = "activo",
            FechaIncorporacion = DateTime.Now
        });

        contexto.Iniciativas.Add(nueva);

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(nueva.Id, usuarioId))!;
    }

    // Modificar una iniciativa existente.
    public async Task<IniciativaDto> ModificarAsync(
        Iniciativa iniciativa,
        IniciativaEntradaDto datos,
        int usuarioId)
    {
        await contexto.Entry(iniciativa)
            .Collection(i => i.Competencias)
            .LoadAsync();

        await contexto.Entry(iniciativa)
            .Collection(i => i.Etiquetas)
            .LoadAsync();

        AsignarDatos(iniciativa, datos);

        await AsignarCompetenciasAsync(
            iniciativa, datos.Competencias);

        await AsignarEtiquetasAsync(
            iniciativa, datos.Etiquetas);

        await contexto.SaveChangesAsync();

        return (await ConsultarAsync(iniciativa.Id, usuarioId))!;
    }

    // Archivar sin eliminar los registros relacionados.
    public async Task ArchivarAsync(Iniciativa iniciativa)
    {
        iniciativa.Estado = "archivada";
        iniciativa.FechaModificacion = DateTime.Now;

        await contexto.SaveChangesAsync();
    }

    // Consultar los integrantes activos.
    public async Task<List<string>> ListarMiembrosAsync(int id)
    {
        return await contexto.IniciativaMiembros
            .Where(m => m.IniciativaId == id &&
                        m.Estado == "activo")
            .Select(m => m.UsuarioId.ToString())
            .ToListAsync();
    }
}