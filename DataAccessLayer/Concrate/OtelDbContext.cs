using System;
using System.Collections.Generic;
using EntityLayer.Concrate;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Concrate;

public partial class OtelDbContext : DbContext
{
    public OtelDbContext()
    {
    }

    public OtelDbContext(DbContextOptions<OtelDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Odalar> Odalars { get; set; }

    public virtual DbSet<Odatipi> Odatipis { get; set; }

    public virtual DbSet<Odeme> Odemes { get; set; }

    public virtual DbSet<Rezervasyon> Rezervasyons { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-RN6M7FFE\\LOCALHOST;Database=OtelDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Odalar>(entity =>
        {
            entity.HasKey(e => e.OdaId);

            entity.ToTable("Odalar");

            entity.Property(e => e.OdaId).HasColumnName("OdaID");
            entity.Property(e => e.Uygunluk).HasColumnName("uygunluk");

            entity.HasOne(d => d.Odatip).WithMany(p => p.Odalars)
                .HasForeignKey(d => d.Odatipid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Odalar_Odatipi");
        });

        modelBuilder.Entity<Odatipi>(entity =>
        {
            entity.ToTable("Odatipi");

            entity.Property(e => e.OdatipiId).HasColumnName("OdatipiID");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Odeme>(entity =>
        {
            entity.ToTable("Odeme");

            entity.Property(e => e.OdemeId).HasColumnName("OdemeID");
            entity.Property(e => e.Odemesekli)
                .HasMaxLength(50)
                .HasColumnName("odemesekli");

            entity.HasOne(d => d.Rezervasyon).WithMany(p => p.Odemes)
                .HasForeignKey(d => d.Rezervasyonid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Odeme_Rezervasyon");

            entity.HasOne(d => d.User).WithMany(p => p.Odemes)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Odeme_User");
        });

        modelBuilder.Entity<Rezervasyon>(entity =>
        {
            entity.ToTable("Rezervasyon");

            entity.Property(e => e.RezervasyonId).HasColumnName("RezervasyonID");

            entity.HasOne(d => d.Oda).WithMany(p => p.Rezervasyons)
                .HasForeignKey(d => d.Odaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rezervasyon_Odatipi");

            entity.HasOne(d => d.User).WithMany(p => p.Rezervasyons)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rezervasyon_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Surname)
                .HasMaxLength(50)
                .HasColumnName("surname");
            entity.Property(e => e.Tc).HasColumnName("tc");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
