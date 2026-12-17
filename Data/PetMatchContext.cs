using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using petmatch_mvc.Models;

namespace petmatch_mvc.Data;

public partial class PetMatchContext : DbContext
{
    public PetMatchContext(DbContextOptions<PetMatchContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animal> Animal { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.IdAnimal).HasName("PK__Animal__951092F0C3574397");

            entity.Property(e => e.Cidade).HasMaxLength(100);
            entity.Property(e => e.Disponivel).HasDefaultValue(true);
            entity.Property(e => e.Especie).HasMaxLength(30);
            entity.Property(e => e.ImagemUrl).HasMaxLength(300);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.Raca).HasMaxLength(100);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF9737273BBD");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D105341038EE12").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.Senha).HasMaxLength(255);
            entity.Property(e => e.Status).HasDefaultValue(true);
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(15)
                .HasDefaultValue("Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
