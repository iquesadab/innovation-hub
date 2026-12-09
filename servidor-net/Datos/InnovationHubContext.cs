using Microsoft.EntityFrameworkCore;
using servidor_dotnet.Modelos;

namespace servidor_dotnet.Datos;

public class InnovationHubContext : DbContext
{
    public InnovationHubContext(
        DbContextOptions<InnovationHubContext> options)
        : base(options)
    {
    }

    // Entidades de la base de datos.
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Competencia> Competencias => Set<Competencia>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
    public DbSet<Iniciativa> Iniciativas => Set<Iniciativa>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<UsuarioCompetencia> UsuarioCompetencias => Set<UsuarioCompetencia>();
    public DbSet<IniciativaMiembro> IniciativaMiembros => Set<IniciativaMiembro>();
    public DbSet<IniciativaCompetencia> IniciativaCompetencias => Set<IniciativaCompetencia>();
    public DbSet<IniciativaEtiqueta> IniciativaEtiquetas => Set<IniciativaEtiqueta>();
    public DbSet<SolicitudCompetencia> SolicitudCompetencias => Set<SolicitudCompetencia>();
    public DbSet<ProyectoMiembro> ProyectoMiembros => Set<ProyectoMiembro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de usuarios.
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");

            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).UseIdentityColumn();

            entity.Property(u => u.Nombre).HasMaxLength(80).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(120).IsRequired();
            entity.Property(u => u.ContrasenaHash).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Carrera).HasMaxLength(100);
            entity.Property(u => u.Disponibilidad).HasMaxLength(200);

            entity.Property(u => u.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(u => u.Correo).IsUnique();
        });

        // Configuración de competencias.
        modelBuilder.Entity<Competencia>(entity =>
        {
            entity.ToTable("Competencias");

            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).UseIdentityColumn();

            entity.Property(c => c.Nombre)
                .HasMaxLength(100).IsRequired();

            entity.HasIndex(c => c.Nombre).IsUnique();
        });

        // Configuración de etiquetas.
        modelBuilder.Entity<Etiqueta>(entity =>
        {
            entity.ToTable("Etiquetas");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();

            entity.Property(e => e.Nombre)
                .HasMaxLength(50).IsRequired();

            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        // Configuración de iniciativas.
        modelBuilder.Entity<Iniciativa>(entity =>
        {
            entity.ToTable("Iniciativas");

            entity.HasKey(i => i.Id);
            entity.Property(i => i.Id).UseIdentityColumn();

            entity.Property(i => i.Titulo).HasMaxLength(150).IsRequired();
            entity.Property(i => i.Tipo).HasMaxLength(60).IsRequired();
            entity.Property(i => i.Categoria).HasMaxLength(100).IsRequired();
            entity.Property(i => i.Resumen).HasMaxLength(500).IsRequired();

            entity.Property(i => i.Descripcion)
                .HasColumnType("nvarchar(max)").IsRequired();

            entity.Property(i => i.Problema).HasMaxLength(3000);
            entity.Property(i => i.Beneficiarios).HasMaxLength(1000);
            entity.Property(i => i.Visibilidad).HasMaxLength(20).IsRequired();

            entity.Property(i => i.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("abierta")
                .IsRequired();

            entity.Property(i => i.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(i => i.FechaModificacion)
                .HasDefaultValueSql("GETDATE()");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Iniciativas_Estado",
                    "Estado IN ('abierta', 'convertida', 'archivada')");

                t.HasCheckConstraint(
                    "CK_Iniciativas_Visibilidad",
                    "Visibilidad IN ('publica', 'institucional', 'restringida', 'privada')");

                t.HasCheckConstraint(
                    "CK_Iniciativas_MiembrosEstimados",
                    "MiembrosEstimados IS NULL OR MiembrosEstimados > 0");
            });

            entity.HasOne(i => i.Propietario)
                .WithMany(u => u.Iniciativas)
                .HasForeignKey(i => i.PropietarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Configuración de solicitudes.
        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.ToTable("Solicitudes");

            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).UseIdentityColumn();

            entity.Property(s => s.Motivo).HasMaxLength(1000).IsRequired();
            entity.Property(s => s.Experiencia).HasMaxLength(1000);
            entity.Property(s => s.Disponibilidad).HasMaxLength(200).IsRequired();

            entity.Property(s => s.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("pendiente")
                .IsRequired();

            entity.Property(s => s.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(s => s.FechaModificacion)
                .HasDefaultValueSql("GETDATE()");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Solicitudes_Estado",
                    "Estado IN ('pendiente', 'aceptada', 'rechazada', 'cancelada')");
            });

            entity.HasOne(s => s.Iniciativa)
                .WithMany(i => i.Solicitudes)
                .HasForeignKey(s => s.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(s => s.Usuario)
                .WithMany(u => u.Solicitudes)
                .HasForeignKey(s => s.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            // Evitar solicitudes pendientes duplicadas.
            entity.HasIndex(s => new { s.IniciativaId, s.UsuarioId })
                .HasDatabaseName("UX_Solicitudes_Pendientes")
                .IsUnique()
                .HasFilter("Estado = 'pendiente'");
        });

        // Configuración de proyectos.
        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.ToTable("Proyectos");

            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).UseIdentityColumn();

            entity.Property(p => p.Nombre).HasMaxLength(150).IsRequired();

            entity.Property(p => p.Descripcion)
                .HasColumnType("nvarchar(max)").IsRequired();

            entity.Property(p => p.Objetivo).HasMaxLength(1000).IsRequired();
            entity.Property(p => p.FechaInicio).HasColumnType("date");
            entity.Property(p => p.RepositorioUrl).HasMaxLength(300);

            entity.Property(p => p.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("planificacion")
                .IsRequired();

            entity.Property(p => p.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(p => p.IniciativaId).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Proyectos_Estado",
                    "Estado IN ('planificacion', 'en desarrollo', 'pausado', 'finalizado', 'archivado')");
            });

            entity.HasOne(p => p.Iniciativa)
                .WithOne(i => i.Proyecto)
                .HasForeignKey<Proyecto>(p => p.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Propietario)
                .WithMany(u => u.ProyectosPropios)
                .HasForeignKey(p => p.PropietarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Relación entre usuarios y competencias.
        modelBuilder.Entity<UsuarioCompetencia>(entity =>
        {
            entity.ToTable("UsuarioCompetencias");

            entity.HasKey(uc => new
            {
                uc.UsuarioId,
                uc.CompetenciaId
            });

            entity.Property(uc => uc.Nivel).HasMaxLength(20);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_UsuarioCompetencias_Nivel",
                    "Nivel IS NULL OR Nivel IN ('basico', 'intermedio', 'avanzado')");
            });

            entity.HasOne(uc => uc.Usuario)
                .WithMany(u => u.Competencias)
                .HasForeignKey(uc => uc.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(uc => uc.Competencia)
                .WithMany(c => c.Usuarios)
                .HasForeignKey(uc => uc.CompetenciaId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Relación entre iniciativas y miembros.
        modelBuilder.Entity<IniciativaMiembro>(entity =>
        {
            entity.ToTable("IniciativaMiembros");

            entity.HasKey(im => new
            {
                im.IniciativaId,
                im.UsuarioId
            });

            entity.Property(im => im.Rol).HasMaxLength(80);

            entity.Property(im => im.FechaIncorporacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(im => im.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("activo")
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_IniciativaMiembros_Estado",
                    "Estado IN ('activo', 'inactivo')");
            });

            entity.HasOne(im => im.Iniciativa)
                .WithMany(i => i.Miembros)
                .HasForeignKey(im => im.IniciativaId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(im => im.Usuario)
                .WithMany(u => u.Participaciones)
                .HasForeignKey(im => im.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Relación entre iniciativas y competencias.
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Competencias)
            .WithMany(c => c.Iniciativas)
            .UsingEntity<IniciativaCompetencia>(
                r => r.HasOne(ic => ic.Competencia)
                    .WithMany()
                    .HasForeignKey(ic => ic.CompetenciaId)
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(ic => ic.Iniciativa)
                    .WithMany()
                    .HasForeignKey(ic => ic.IniciativaId)
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("IniciativaCompetencias");

                    j.HasKey(ic => new
                    {
                        ic.IniciativaId,
                        ic.CompetenciaId
                    });
                });

        // Relación entre iniciativas y etiquetas.
        modelBuilder.Entity<Iniciativa>()
            .HasMany(i => i.Etiquetas)
            .WithMany(e => e.Iniciativas)
            .UsingEntity<IniciativaEtiqueta>(
                r => r.HasOne(ie => ie.Etiqueta)
                    .WithMany()
                    .HasForeignKey(ie => ie.EtiquetaId)
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(ie => ie.Iniciativa)
                    .WithMany()
                    .HasForeignKey(ie => ie.IniciativaId)
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("IniciativaEtiquetas");

                    j.HasKey(ie => new
                    {
                        ie.IniciativaId,
                        ie.EtiquetaId
                    });
                });

        // Relación entre solicitudes y competencias.
        modelBuilder.Entity<Solicitud>()
            .HasMany(s => s.Competencias)
            .WithMany(c => c.Solicitudes)
            .UsingEntity<SolicitudCompetencia>(
                r => r.HasOne(sc => sc.Competencia)
                    .WithMany()
                    .HasForeignKey(sc => sc.CompetenciaId)
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(sc => sc.Solicitud)
                    .WithMany()
                    .HasForeignKey(sc => sc.SolicitudId)
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("SolicitudCompetencias");

                    j.HasKey(sc => new
                    {
                        sc.SolicitudId,
                        sc.CompetenciaId
                    });
                });

        // Relación entre proyectos y miembros.
        modelBuilder.Entity<Proyecto>()
            .HasMany(p => p.Miembros)
            .WithMany(u => u.ProyectosMiembro)
            .UsingEntity<ProyectoMiembro>(
                r => r.HasOne(pm => pm.Usuario)
                    .WithMany()
                    .HasForeignKey(pm => pm.UsuarioId)
                    .OnDelete(DeleteBehavior.NoAction),

                l => l.HasOne(pm => pm.Proyecto)
                    .WithMany()
                    .HasForeignKey(pm => pm.ProyectoId)
                    .OnDelete(DeleteBehavior.NoAction),

                j =>
                {
                    j.ToTable("ProyectoMiembros");

                    j.HasKey(pm => new
                    {
                        pm.ProyectoId,
                        pm.UsuarioId
                    });
                });
    }
}