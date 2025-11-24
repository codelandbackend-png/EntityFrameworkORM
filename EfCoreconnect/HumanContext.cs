using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfCoreconnect;

public partial class HumanContext : DbContext
{
    public HumanContext()
    {
    }

    public HumanContext(DbContextOptions<HumanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Developer> Developers { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentName> StudentNames { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Human;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Developer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Develope__3214EC071BE189C7");

            entity.ToTable("Developer");

            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.Surname).HasMaxLength(250);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC07D3DE8B73");

            entity.ToTable("Student");

            entity.Property(e => e.Deleted).HasDefaultValue(0);
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.Surname).HasMaxLength(250);
        });

        modelBuilder.Entity<StudentName>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("StudentName");

            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Teacher__3214EC0791FD490A");

            entity.ToTable("Teacher");

            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.Surname).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
