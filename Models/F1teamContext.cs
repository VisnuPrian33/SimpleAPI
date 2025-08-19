using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SimpleAPI.Models;

public partial class F1teamContext : DbContext
{
    public F1teamContext()
    {
    }

    public F1teamContext(DbContextOptions<F1teamContext> options)
        : base(options)
    {
    }

    public virtual DbSet<F1team> F1teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=DESKTOP-Q4LIC46;database=F1Team;integrated security=true;trustservercertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<F1team>(entity =>
        {
            entity.ToTable("F1Teams");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C167A12C0");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
