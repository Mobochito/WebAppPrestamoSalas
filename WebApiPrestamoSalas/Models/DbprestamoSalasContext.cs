using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApiPrestamoSalas.Models;

public partial class DbprestamoSalasContext : DbContext
{
    public DbprestamoSalasContext()
    {
    }

    public DbprestamoSalasContext(DbContextOptions<DbprestamoSalasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblCobro> TblCobros { get; set; }

    public virtual DbSet<TblEstado> TblEstados { get; set; }

    public virtual DbSet<TblPersona> TblPersonas { get; set; }

    public virtual DbSet<TblProcedenciaCapital> TblProcedenciaCapitals { get; set; }

    public virtual DbSet<TblRenovacion> TblRenovacions { get; set; }

    public virtual DbSet<TblSolicitudDet> TblSolicitudDets { get; set; }

    public virtual DbSet<TblSolicitudcab> TblSolicitudcabs { get; set; }

    public virtual DbSet<TblTipoPlazo> TblTipoPlazos { get; set; }

    public virtual DbSet<TblUsuario> TblUsuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblCobro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblCobro__3214EC07CD0D9552");

            entity.ToTable("tblCobro");

            entity.HasIndex(e => e.IdSolicitudCab, "IX_tblCobro_IdSolicitudCab");

            entity.Property(e => e.DiasPorMora).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Monto).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.MontoPorMora).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Observación)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdSolicitudDetNavigation).WithMany(p => p.TblCobros)
                .HasForeignKey(d => d.IdSolicitudDet)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblCobro_tblSolicitudDet");
        });

        modelBuilder.Entity<TblEstado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblEstad__3214EC072297F820");

            entity.ToTable("tblEstado");

            entity.Property(e => e.BstAplicaParaCabecera).HasColumnName("bstAplicaParaCabecera");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblPersona>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblPerso__3214EC07E4EF51ED");

            entity.ToTable("tblPersona");

            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblProcedenciaCapital>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblProce__3214EC07A1435C58");

            entity.ToTable("tblProcedenciaCapital");

            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblRenovacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblRenov__3214EC072BE14AB5");

            entity.ToTable("tblRenovacion");

            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdTipoPlazoNavigation).WithMany(p => p.TblRenovacions)
                .HasForeignKey(d => d.IdTipoPlazo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblRenovacion_tblTipoPlazo");
        });

        modelBuilder.Entity<TblSolicitudDet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblSolic__3214EC0711213992");

            entity.ToTable("tblSolicitudDet");

            entity.Property(e => e.BstPagado).HasColumnName("bstPagado");
            entity.Property(e => e.Capital).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.IdRenovacion).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Interes).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Monto).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Observacion)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.TblSolicitudDets)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudDet_tblEstado");

            entity.HasOne(d => d.IdSolicitudCabNavigation).WithMany(p => p.TblSolicitudDets)
                .HasForeignKey(d => d.IdSolicitudCab)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudDet_tblSolicitudcab");
        });

        modelBuilder.Entity<TblSolicitudcab>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblSolic__3214EC070DE507CF");

            entity.ToTable("tblSolicitudcab");

            entity.HasIndex(e => e.IdEstado, "IX_tblSolicitudcab_IdEstado");

            entity.HasIndex(e => e.IdPersona, "IX_tblSolicitudcab_IdPersona");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Monto).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.Observación)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.PorcentajeInteres).HasColumnType("numeric(6, 2)");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.TblSolicitudcabs)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudcab_tblEstado");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.TblSolicitudcabs)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudcab_tblPersona");

            entity.HasOne(d => d.IdProcedenciaCapitalNavigation).WithMany(p => p.TblSolicitudcabs)
                .HasForeignKey(d => d.IdProcedenciaCapital)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudcab_tblProcedenciaCapital");

            entity.HasOne(d => d.IdTipoPlazoNavigation).WithMany(p => p.TblSolicitudcabs)
                .HasForeignKey(d => d.IdTipoPlazo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tblSolicitudcab_tblTipoPlazo");
        });

        modelBuilder.Entity<TblTipoPlazo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblTipoP__3214EC0797F5BE7B");

            entity.ToTable("tblTipoPlazo");

            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tblUsuar__3214EC076CD8C9FA");

            entity.ToTable("tblUsuario");

            entity.Property(e => e.Contrasenia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Usuario)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
