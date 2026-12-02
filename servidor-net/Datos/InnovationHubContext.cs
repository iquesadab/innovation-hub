using Microsoft.EntityFrameworkCore;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Datos;

// Contexto que permite la comunicación con la base de datos InnovationHub.
public class InnovationHubContext : DbContext
{
    // Constructor que recibe la configuración del contexto.
    public InnovationHubContext(
        DbContextOptions<InnovationHubContext> options) : base(options)
    {
    }

    // Entidades principales.
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Iniciativa> Iniciativas => Set<Iniciativa>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Competencia> Competencias => Set<Competencia>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();

    // Entidades intermedias con atributos adicionales.
    public DbSet<UsuarioCompetencia> UsuarioCompetencias
        => Set<UsuarioCompetencia>();

    public DbSet<IniciativaMiembro> IniciativaMiembros
        => Set<IniciativaMiembro>();

    // Entidades intermedias que únicamente contienen llaves foráneas.
    public DbSet<Dictionary<string, object>> IniciativaCompetencias
        => Set<Dictionary<string, object>>("IniciativaCompetencias");

    public DbSet<Dictionary<string, object>> IniciativaEtiquetas
        => Set<Dictionary<string, object>>("IniciativaEtiquetas");

    public DbSet<Dictionary<string, object>> SolicitudCompetencias
        => Set<Dictionary<string, object>>("SolicitudCompetencias");

    public DbSet<Dictionary<string, object>> ProyectoMiembros
        => Set<Dictionary<string, object>>("ProyectoMiembros");

    // Configuración de las entidades y sus relaciones.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==================================================
        // USUARIOS
        // ==================================================

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");

            // Llave primaria autoincremental.
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).UseIdentityColumn();

            // Configuración de las propiedades.
            entity.Property(u => u.Nombre).HasMaxLength(80).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(120).IsRequired();
            entity.Property(u => u.ContrasenaHash).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Carrera).HasMaxLength(100);
            entity.Property(u => u.Disponibilidad).HasMaxLength(200);

            // Valor predeterminado de la fecha de creación.
            entity.Property(u => u.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            // El correo no se puede repetir.
            entity.HasIndex(u => u.Correo).IsUnique();
        });

        // ==================================================
        // COMPETENCIAS
        // ==================================================

        modelBuilder.Entity<Competencia>(entity =>
        {
            entity.ToTable("Competencias");

            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).UseIdentityColumn();

            entity.Property(c => c.Nombre).HasMaxLength(100).IsRequired();

            // El nombre de la competencia debe ser único.
            entity.HasIndex(c => c.Nombre).IsUnique();
        });

        // ==================================================
        // ETIQUETAS
        // ==================================================

        modelBuilder.Entity<Etiqueta>(entity =>
        {
            entity.ToTable("Etiquetas");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();

            entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();

            // El nombre de la etiqueta debe ser único.
            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        // ==================================================
        // INICIATIVAS
        // ==================================================

        modelBuilder.Entity<Iniciativa>(entity =>
        {
            entity.ToTable("Iniciativas");

            entity.HasKey(i => i.Id);
            entity.Property(i => i.Id).UseIdentityColumn();

            // Configuración de las propiedades.
            entity.Property(i => i.Titulo).HasMaxLength(150).IsRequired();
            entity.Property(i => i.Tipo).HasMaxLength(60).IsRequired();
            entity.Property(i => i.Categoria).HasMaxLength(100).IsRequired();
            entity.Property(i => i.Resumen).HasMaxLength(500).IsRequired();
            entity.Property(i => i.Descripcion).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(i => i.Problema).HasMaxLength(3000);
            entity.Property(i => i.Beneficiarios).HasMaxLength(1000);
            entity.Property(i => i.Visibilidad).HasMaxLength(20).IsRequired();

            // Estado predeterminado de una iniciativa.
            entity.Property(i => i.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("abierta")
                .IsRequired();

            // Fechas predeterminadas.
            entity.Property(i => i.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(i => i.FechaModificacion)
                .HasDefaultValueSql("GETDATE()");

            // Restricciones CHECK de SQL Server.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Iniciativas_Estado",
                    "[Estado] IN ('abierta', 'convertida', 'archivada')");

                t.HasCheckConstraint(
                    "CK_Iniciativas_Visibilidad",
                    "[Visibilidad] IN ('publica', 'institucional', 'restringida', 'privada')");

                t.HasCheckConstraint(
                    "CK_Iniciativas_MiembrosEstimados",
                    "[MiembrosEstimados] IS NULL OR [MiembrosEstimados] > 0");
            });

            // Un usuario puede ser propietario de varias iniciativas.
            entity.HasOne(i => i.Propietario)
                .WithMany(u => u.Iniciativas)
                .HasForeignKey(i => i.PropietarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ==================================================
        // SOLICITUDES
        // ==================================================

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.ToTable("Solicitudes");

            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).UseIdentityColumn();

            // Configuración de las propiedades.
            entity.Property(s => s.Motivo).HasMaxLength(1000).IsRequired();
            entity.Property(s => s.Experiencia).HasMaxLength(1000);
            entity.Property(s => s.Disponibilidad).HasMaxLength(200).IsRequired();

            // Estado predeterminado de una solicitud.
            entity.Property(s => s.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("pendiente")
                .IsRequired();

            // Fechas predeterminadas.
            entity.Property(s => s.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(s => s.FechaModificacion)
                .HasDefaultValueSql("GETDATE()");

            // Estados permitidos para una solicitud.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Solicitudes_Estado",
                    "[Estado] IN ('pendiente', 'aceptada', 'rechazada', 'cancelada')");
            });

            // Una iniciativa puede recibir varias solicitudes.
            entity.HasOne(s => s.Iniciativa)
                .WithMany(i => i.Solicitudes)
                .HasForeignKey(s => s.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Un usuario puede realizar varias solicitudes.
            entity.HasOne(s => s.Usuario)
                .WithMany(u => u.Solicitudes)
                .HasForeignKey(s => s.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ==================================================
        // PROYECTOS
        // ==================================================

        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.ToTable("Proyectos");

            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).UseIdentityColumn();

            // Configuración de las propiedades.
            entity.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Descripcion).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(p => p.Objetivo).HasMaxLength(1000).IsRequired();
            entity.Property(p => p.FechaInicio).HasColumnType("date");
            entity.Property(p => p.RepositorioUrl).HasMaxLength(300);

            // Estado predeterminado de un proyecto.
            entity.Property(p => p.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("planificacion")
                .IsRequired();

            entity.Property(p => p.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            // Estados permitidos para un proyecto.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Proyectos_Estado",
                    "[Estado] IN ('planificacion', 'en desarrollo', 'pausado', 'finalizado', 'archivado')");
            });

            // Una iniciativa solamente puede convertirse en un proyecto.
            entity.HasIndex(p => p.IniciativaId).IsUnique();

            // Relación de uno a uno entre iniciativa y proyecto.
            entity.HasOne(p => p.Iniciativa)
                .WithOne(i => i.Proyecto)
                .HasForeignKey<Proyecto>(p => p.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Un usuario puede ser propietario de varios proyectos.
            entity.HasOne(p => p.Propietario)
                .WithMany(u => u.ProyectosPropios)
                .HasForeignKey(p => p.PropietarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ==================================================
        // USUARIO COMPETENCIAS
        // ==================================================

        modelBuilder.Entity<UsuarioCompetencia>(entity =>
        {
            entity.ToTable("UsuarioCompetencias");

            // Llave primaria compuesta.
            entity.HasKey(uc => new
            {
                uc.UsuarioId,
                uc.CompetenciaId
            });

            entity.Property(uc => uc.Nivel).HasMaxLength(20);

            // Niveles permitidos para una competencia.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_UsuarioCompetencias_Nivel",
                    "[Nivel] IS NULL OR [Nivel] IN ('basico', 'intermedio', 'avanzado')");
            });

            // Relación con Usuarios.
            entity.HasOne(uc => uc.Usuario)
                .WithMany(u => u.Competencias)
                .HasForeignKey(uc => uc.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación con Competencias.
            entity.HasOne(uc => uc.Competencia)
                .WithMany(c => c.Usuarios)
                .HasForeignKey(uc => uc.CompetenciaId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ==================================================
        // INICIATIVA MIEMBROS
        // ==================================================

        modelBuilder.Entity<IniciativaMiembro>(entity =>
        {
            entity.ToTable("IniciativaMiembros");

            // Llave primaria compuesta.
            entity.HasKey(im => new
            {
                im.IniciativaId,
                im.UsuarioId
            });

            entity.Property(im => im.Rol).HasMaxLength(80);

            // Valores predeterminados.
            entity.Property(im => im.FechaIncorporacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(im => im.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("activo")
                .IsRequired();

            // Estados permitidos para un miembro.
            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_IniciativaMiembros_Estado",
                    "[Estado] IN ('activo', 'inactivo')");
            });

            // Relación con Iniciativas.
            entity.HasOne(im => im.Iniciativa)
                .WithMany(i => i.Miembros)
                .HasForeignKey(im => im.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            // Relación con Usuarios.
            entity.HasOne(im => im.Usuario)
                .WithMany(u => u.Participaciones)
                .HasForeignKey(im => im.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ==================================================
        // INICIATIVA COMPETENCIAS
        // ==================================================

        // Una iniciativa puede requerir varias competencias
        // y una competencia puede pertenecer a varias iniciativas.
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Competencias)
            .WithMany(c => c.Iniciativas)
            .UsingEntity(
                "IniciativaCompetencias",

                r => r.HasOne(typeof(Competencia))
                    .WithMany()
                    .HasForeignKey("CompetenciaId")
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(typeof(Iniciativa))
                    .WithMany()
                    .HasForeignKey("IniciativaId")
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("IniciativaCompetencias");
                    j.HasKey("IniciativaId", "CompetenciaId");
                });

        // ==================================================
        // INICIATIVA ETIQUETAS
        // ==================================================

        // Una iniciativa puede tener varias etiquetas
        // y una etiqueta puede pertenecer a varias iniciativas.
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Etiquetas)
            .WithMany(e => e.Iniciativas)
            .UsingEntity(
                "IniciativaEtiquetas",

                r => r.HasOne(typeof(Etiqueta))
                    .WithMany()
                    .HasForeignKey("EtiquetaId")
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(typeof(Iniciativa))
                    .WithMany()
                    .HasForeignKey("IniciativaId")
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("IniciativaEtiquetas");
                    j.HasKey("IniciativaId", "EtiquetaId");
                });

        // ==================================================
        // SOLICITUD COMPETENCIAS
        // ==================================================

        // Una solicitud puede incluir varias competencias
        // y una competencia puede aparecer en varias solicitudes.
        modelBuilder.Entity<Solicitud>()
            .HasMany(s => s.Competencias)
            .WithMany(c => c.Solicitudes)
            .UsingEntity(
                "SolicitudCompetencias",

                r => r.HasOne(typeof(Competencia))
                    .WithMany()
                    .HasForeignKey("CompetenciaId")
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(typeof(Solicitud))
                    .WithMany()
                    .HasForeignKey("SolicitudId")
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("SolicitudCompetencias");
                    j.HasKey("SolicitudId", "CompetenciaId");
                });

        // ==================================================
        // PROYECTO MIEMBROS
        // ==================================================

        // Un proyecto puede tener varios usuarios como miembros
        // y un usuario puede participar en varios proyectos.
        modelBuilder.Entity<Proyecto>()
            .HasMany(p => p.Miembros)
            .WithMany(u => u.ProyectosMiembro)
            .UsingEntity(
                "ProyectoMiembros",

                r => r.HasOne(typeof(Usuario))
                    .WithMany()
                    .HasForeignKey("UsuarioId")
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(typeof(Proyecto))
                    .WithMany()
                    .HasForeignKey("ProyectoId")
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("ProyectoMiembros");
                    j.HasKey("ProyectoId", "UsuarioId");
                });
    }
}