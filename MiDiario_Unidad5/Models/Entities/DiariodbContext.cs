using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace MiDiario_Unidad5.Models.Entities;

public partial class DiariodbContext : DbContext
{
    public DiariodbContext()
    {
    }

    public DiariodbContext(DbContextOptions<DiariodbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Imagenes> Imagenes { get; set; }

    public virtual DbSet<Notas> Notas { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=74.208.227.77;user=user1;password=root;database=diariodb", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.44-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Imagenes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("imagenes");

            entity.HasIndex(e => e.IdNota, "fkimgs_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdNota).HasColumnName("idNota");
            entity.Property(e => e.Ruta)
                .HasMaxLength(256)
                .HasColumnName("ruta");

            entity.HasOne(d => d.IdNotaNavigation).WithMany(p => p.Imagenes)
                .HasForeignKey(d => d.IdNota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkimgs");
        });

        modelBuilder.Entity<Notas>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("notas");

            entity.HasIndex(e => e.Idusuario, "fk_tareausuario_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contenido).HasColumnName("contenido");
            entity.Property(e => e.FechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Titulo)
                .HasMaxLength(45)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdusuarioNavigation).WithMany(p => p.Notas)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tareausuario");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usuarios");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(256)
                .HasColumnName("contrasena");
            entity.Property(e => e.Correo)
                .HasMaxLength(45)
                .HasColumnName("correo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
