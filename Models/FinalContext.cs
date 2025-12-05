using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebAppHr2.Models;

public partial class FinalContext : DbContext
{
    public FinalContext()
    {
    }

    public FinalContext(DbContextOptions<FinalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administradors { get; set; }

    public virtual DbSet<Aprendiz> Aprendizs { get; set; }

    public virtual DbSet<Equipo> Equipos { get; set; }

    public virtual DbSet<Ficha> Fichas { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<MensajeGrupo> MensajeGrupos { get; set; }

    public virtual DbSet<Perfil> Perfils { get; set; }

    public virtual DbSet<Programacion> Programacions { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
   

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PRIMARY");

            entity.ToTable("administrador");

            entity.HasIndex(e => e.IdUsuario, "fk_admin_usuario");

            entity.Property(e => e.IdAdministrador)
                .HasColumnType("int(11)")
                .HasColumnName("id_administrador");
            entity.Property(e => e.Area)
                .HasMaxLength(100)
                .HasColumnName("area");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("id_usuario");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Administradors)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_admin_usuario");
        });

        modelBuilder.Entity<Aprendiz>(entity =>
        {
            entity.HasKey(e => e.IdAprendiz).HasName("PRIMARY");

            entity.ToTable("aprendiz");

            entity.HasIndex(e => e.IdFicha, "fk_aprendiz_ficha");

            entity.HasIndex(e => e.IdUsuario, "fk_aprendiz_usuario");

            entity.Property(e => e.IdAprendiz)
                .HasColumnType("int(11)")
                .HasColumnName("id_aprendiz");
            entity.Property(e => e.FichaFormacion)
                .HasMaxLength(255)
                .HasColumnName("ficha_formacion");
            entity.Property(e => e.IdFicha)
                .HasColumnType("int(11)")
                .HasColumnName("id_ficha");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.ProgramaFormacion)
                .HasMaxLength(255)
                .HasColumnName("programa_formacion");

            entity.HasOne(d => d.IdFichaNavigation).WithMany(p => p.Aprendizs)
                .HasForeignKey(d => d.IdFicha)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_aprendiz_ficha");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Aprendizs)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_aprendiz_usuario");
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.IdEquipo).HasName("PRIMARY");

            entity.ToTable("equipos");

            entity.HasIndex(e => e.IdUsuario, "fk_equipo_usuario");

            entity.Property(e => e.IdEquipo)
                .HasColumnType("int(11)")
                .HasColumnName("id_equipo");
            entity.Property(e => e.Estado)
                .HasColumnType("int(11)")
                .HasColumnName("estado");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.MarcaModelo)
                .HasMaxLength(255)
                .HasColumnName("marca_modelo");
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(255)
                .HasColumnName("numero_serie");
            entity.Property(e => e.TipoEquipo)
                .HasMaxLength(255)
                .HasColumnName("tipo_equipo");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Equipos)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_equipo_usuario");
        });

        modelBuilder.Entity<Ficha>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("fichas");

            entity.HasIndex(e => e.FichaFormacion, "numero_ficha").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.FichaFormacion)
                .HasMaxLength(20)
                .HasColumnName("ficha_formacion");
            entity.Property(e => e.Jornada)
                .HasColumnType("enum('Mañana','Tarde','Noche')")
                .HasColumnName("jornada");
            entity.Property(e => e.ProgramaFormacion)
                .HasMaxLength(100)
                .HasColumnName("programa_formacion");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("instructor");

            entity.HasIndex(e => e.IdUsuario, "fk_instructor_usuario");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Certificados)
                .HasMaxLength(255)
                .HasColumnName("certificados");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .HasColumnName("contrasena");
            entity.Property(e => e.Correo)
                .HasMaxLength(255)
                .HasColumnName("correo");
            entity.Property(e => e.Especialidad)
                .HasMaxLength(255)
                .HasColumnName("especialidad");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Instructors)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_instructor_usuario");
        });

        modelBuilder.Entity<MensajeGrupo>(entity =>
        {
            entity.HasKey(e => e.IdMensaje).HasName("PRIMARY");

            entity.ToTable("mensaje_grupo");

            entity.HasIndex(e => e.IdEmisor, "FKc8rv7vvneravgsos67t8cy6vi");

            entity.Property(e => e.IdMensaje)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_mensaje");
            entity.Property(e => e.FechaEnvio)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_envio");
            entity.Property(e => e.Ficha)
                .HasMaxLength(255)
                .HasColumnName("ficha");
            entity.Property(e => e.IdEmisor)
                .HasColumnType("int(11)")
                .HasColumnName("id_emisor");
            entity.Property(e => e.Mensaje)
                .HasMaxLength(255)
                .HasColumnName("mensaje");
            entity.Property(e => e.NombreArchivo)
                .HasMaxLength(255)
                .HasColumnName("nombre_archivo");
            entity.Property(e => e.NombreEmisor)
                .HasMaxLength(255)
                .HasColumnName("nombre_emisor");
            entity.Property(e => e.RolEmisor)
                .HasMaxLength(255)
                .HasColumnName("rol_emisor");

            entity.HasOne(d => d.IdEmisorNavigation).WithMany(p => p.MensajeGrupos)
                .HasForeignKey(d => d.IdEmisor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKc8rv7vvneravgsos67t8cy6vi");
        });

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil).HasName("PRIMARY");

            entity.ToTable("perfil");

            entity.Property(e => e.IdPerfil)
                .HasColumnType("int(11)")
                .HasColumnName("id_perfil");
            entity.Property(e => e.NombrePerfil)
                .HasMaxLength(255)
                .HasColumnName("nombre_perfil");
        });

        modelBuilder.Entity<Programacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("programacion");

            entity.HasIndex(e => e.InstructorId, "fk_programacion_instructor");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Aula)
                .HasMaxLength(255)
                .HasColumnName("aula");
            entity.Property(e => e.Curso)
                .HasMaxLength(255)
                .HasColumnName("curso");
            entity.Property(e => e.Dia)
                .HasMaxLength(255)
                .HasColumnName("dia");
            entity.Property(e => e.HoraFin)
                .HasMaxLength(255)
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasMaxLength(255)
                .HasColumnName("hora_inicio");
            entity.Property(e => e.InstructorId)
                .HasColumnType("int(11)")
                .HasColumnName("instructor_id");
            entity.Property(e => e.NombreFicha)
                .HasMaxLength(255)
                .HasColumnName("nombre_ficha");
            entity.Property(e => e.Trimestre)
                .HasMaxLength(255)
                .HasColumnName("trimestre");

            entity.HasOne(d => d.Instructor).WithMany(p => p.Programacions)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_programacion_instructor");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.IdPerfil, "fk_usuario_perfil");

            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(255)
                .HasColumnName("apellidos");
            entity.Property(e => e.Correo)
                .HasMaxLength(255)
                .HasColumnName("correo");
            entity.Property(e => e.Estado)
                .HasColumnType("int(11)")
                .HasColumnName("estado");
            entity.Property(e => e.IdPerfil)
                .HasColumnType("int(11)")
                .HasColumnName("id_perfil");
            entity.Property(e => e.NoDocumento)
                .HasMaxLength(255)
                .HasColumnName("no_documento");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(255)
                .HasColumnName("nombre_usuario");
            entity.Property(e => e.Nombres)
                .HasMaxLength(255)
                .HasColumnName("nombres");
            entity.Property(e => e.PassUsuario)
                .HasMaxLength(255)
                .HasColumnName("pass_usuario");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_usuario_perfil");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
