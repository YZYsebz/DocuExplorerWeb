using DocuExplorerWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Carpeta> Carpetas => Set<Carpeta>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<DocumentoArchivo> DocumentoArchivos => Set<DocumentoArchivo>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<EstadoDocumento> EstadosDocumento => Set<EstadoDocumento>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
    public DbSet<DocumentoEtiqueta> DocumentoEtiquetas => Set<DocumentoEtiqueta>();
    public DbSet<AccionHistorial> AccionesHistorial => Set<AccionHistorial>();
    public DbSet<HistorialDocumento> HistorialDocumentos => Set<HistorialDocumento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(x => x.IdRol);
            entity.HasIndex(x => x.NombreRol).IsUnique();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(x => x.IdUsuario);
            entity.HasIndex(x => x.Correo).IsUnique();
            entity.HasOne(x => x.Rol).WithMany(x => x.Usuarios).HasForeignKey(x => x.IdRol)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Carpeta>(entity =>
        {
            entity.HasKey(x => x.IdCarpeta);
            entity.HasIndex(x => x.NombreCarpeta);
            entity.HasIndex(x => new { x.IdCarpetaPadre, x.NombreCarpeta })
                .IsUnique().HasFilter("[Activa] = 1");
            entity.ToTable(x => x.HasCheckConstraint("CK_Carpetas_NoAutoReferencia",
                "[IdCarpetaPadre] IS NULL OR [IdCarpetaPadre] <> [IdCarpeta]"));
            entity.HasOne(x => x.CarpetaPadre).WithMany(x => x.Subcarpetas)
                .HasForeignKey(x => x.IdCarpetaPadre).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.UsuarioCreador).WithMany(x => x.CarpetasCreadas)
                .HasForeignKey(x => x.IdUsuarioCreador).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TipoDocumento>(entity =>
        {
            entity.HasKey(x => x.IdTipoDocumento);
            entity.HasIndex(x => x.Extension).IsUnique();
        });

        modelBuilder.Entity<EstadoDocumento>(entity =>
        {
            entity.HasKey(x => x.IdEstadoDocumento);
            entity.HasIndex(x => x.NombreEstado).IsUnique();
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(x => x.IdDocumento);
            entity.HasIndex(x => x.Titulo);
            entity.HasIndex(x => x.IdCarpeta);
            entity.HasIndex(x => x.IdTipoDocumento);
            entity.HasIndex(x => x.IdEstadoDocumento);
            entity.HasIndex(x => new { x.IdCarpeta, x.Titulo }).IsUnique()
                .HasFilter("[Activo] = 1");
            entity.HasOne(x => x.Carpeta).WithMany(x => x.Documentos)
                .HasForeignKey(x => x.IdCarpeta).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TipoDocumento).WithMany(x => x.Documentos)
                .HasForeignKey(x => x.IdTipoDocumento).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.EstadoDocumento).WithMany(x => x.Documentos)
                .HasForeignKey(x => x.IdEstadoDocumento).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.UsuarioCreador).WithMany(x => x.DocumentosCreados)
                .HasForeignKey(x => x.IdUsuarioCreador).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DocumentoArchivo>(entity =>
        {
            entity.HasKey(x => x.IdDocumentoArchivo);
            entity.HasIndex(x => x.IdDocumento).IsUnique();
            entity.HasIndex(x => x.HashArchivo);
            entity.Property(x => x.ContenidoTextoExtraido).HasColumnType("nvarchar(max)");
            entity.ToTable(x => x.HasCheckConstraint("CK_DocumentoArchivo_Tamanio", "[TamanioBytes] > 0"));
            entity.HasOne(x => x.Documento).WithOne(x => x.Archivo)
                .HasForeignKey<DocumentoArchivo>(x => x.IdDocumento)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Etiqueta>(entity =>
        {
            entity.HasKey(x => x.IdEtiqueta);
            entity.HasIndex(x => x.NombreEtiqueta).IsUnique();
        });

        modelBuilder.Entity<DocumentoEtiqueta>(entity =>
        {
            entity.HasKey(x => new { x.IdDocumento, x.IdEtiqueta });
            entity.HasOne(x => x.Documento).WithMany(x => x.DocumentoEtiquetas)
                .HasForeignKey(x => x.IdDocumento).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Etiqueta).WithMany(x => x.DocumentoEtiquetas)
                .HasForeignKey(x => x.IdEtiqueta).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AccionHistorial>(entity =>
        {
            entity.HasKey(x => x.IdAccionHistorial);
            entity.HasIndex(x => x.NombreAccion).IsUnique();
        });

        modelBuilder.Entity<HistorialDocumento>(entity =>
        {
            entity.HasKey(x => x.IdHistorial);
            entity.HasIndex(x => x.FechaAccion);
            entity.Property(x => x.ValorAnterior).HasColumnType("nvarchar(max)");
            entity.Property(x => x.ValorNuevo).HasColumnType("nvarchar(max)");
            entity.HasOne(x => x.Usuario).WithMany(x => x.Historial)
                .HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Documento).WithMany(x => x.Historial)
                .HasForeignKey(x => x.IdDocumento).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.Carpeta).WithMany(x => x.Historial)
                .HasForeignKey(x => x.IdCarpeta).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.Etiqueta).WithMany(x => x.Historial)
                .HasForeignKey(x => x.IdEtiqueta).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.AccionHistorial).WithMany(x => x.Historial)
                .HasForeignKey(x => x.IdAccionHistorial).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
