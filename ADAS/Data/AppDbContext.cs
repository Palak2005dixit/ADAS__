using System;
using System.Collections.Generic;
using ADAS.Models;
using Microsoft.EntityFrameworkCore;

namespace ADAS.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // USERS TABLE
    public virtual DbSet<User> Users { get; set; }

    // FORGOT PASSWORD TABLE
    public DbSet<ForgotPasswordRequest> ForgotPasswordRequests { get; set; }

    // DEVICE TRACKING TABLE
    public DbSet<DeviceTracking> DeviceTrackings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=adasdb;Username=postgres;password=123");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // USER TABLE
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Users_pkey");

            entity.Property(e => e.Password)
                .HasMaxLength(200);

            entity.Property(e => e.UserId)
                .HasMaxLength(50);
        });

        // DEVICE TRACKING TABLE
        modelBuilder.Entity<DeviceTracking>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.VehicleNo)
                .HasMaxLength(100);

            entity.Property(e => e.CameraName)
                .HasMaxLength(100);

            entity.Property(e => e.EventType)
                .HasMaxLength(100);

            entity.Property(e => e.ViolationType)
                .HasMaxLength(100);

            entity.Property(e => e.Status)
                .HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}