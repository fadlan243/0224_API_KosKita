using KosKita.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Kamar> Kamar => Set<Kamar>();
    public DbSet<Penghuni> Penghuni => Set<Penghuni>();
    public DbSet<Pembayaran> Pembayaran => Set<Pembayaran>();
    public DbSet<Keluhan> Keluhan => Set<Keluhan>();
    public DbSet<Pengumuman> Pengumuman => Set<Pengumuman>();
    public DbSet<Fasilitas> Fasilitas => Set<Fasilitas>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // =========================
        // USER
        // =========================
        mb.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);

            // Pertahankan konfigurasi User yang sudah ada di proyekmu.
        });

        // =========================
        // REFRESH TOKEN
        // =========================
        mb.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasKey(x => x.Id);

            // Pertahankan konfigurasi RefreshToken yang sudah ada di proyekmu.
        });

        // =========================
        // KAMAR
        // =========================
        mb.Entity<Kamar>(e =>
        {
            e.ToTable("Kamar");
            e.HasKey(x => x.Id);

            // Pertahankan konfigurasi Kamar yang sudah ada di proyekmu.
        });

        // =========================
        // PENGHUNI
        // =========================
        mb.Entity<Penghuni>(e =>
        {
            e.ToTable("Penghuni");
            e.HasKey(x => x.Id);

            // Pertahankan konfigurasi Penghuni yang sudah ada di proyekmu.
        });

        // =========================
        // PEMBAYARAN
        // =========================
        mb.Entity<Pembayaran>(e =>
        {
            e.ToTable("Pembayaran");
            e.HasKey(x => x.Id);

            e.HasIndex(x => new { x.PenghuniId, x.Bulan, x.Tahun })
                .IsUnique();

            e.Property(x => x.Jumlah)
                .HasColumnType("decimal(12,2)");

            e.Property(x => x.Status)
                .HasMaxLength(30);

            e.Property(x => x.BuktiPath)
                .HasMaxLength(255);

            e.Property(x => x.AlasanPenolakan)
                .HasMaxLength(500);

            e.HasOne(x => x.Penghuni)
                .WithMany(x => x.Pembayaran)
                .HasForeignKey(x => x.PenghuniId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // KELUHAN
        // =========================
        mb.Entity<Keluhan>(e =>
        {
            e.ToTable("Keluhan");
            e.HasKey(x => x.Id);

            // Pertahankan konfigurasi Keluhan yang sudah ada di proyekmu.
        });

        // =========================
        // PENGUMUMAN
        // =========================
        mb.Entity<Pengumuman>(e =>
        {
            e.ToTable("Pengumuman");
            e.HasKey(x => x.Id);

            e.Property(x => x.Judul)
                .IsRequired();

            e.Property(x => x.Isi)
                .IsRequired();

            e.HasOne(x => x.User)
                .WithMany(x => x.PengumumanDibuat)
                .HasForeignKey(x => x.CreatedBy)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // FASILITAS
        // =========================
        mb.Entity<Fasilitas>(e =>
        {
            e.ToTable("Fasilitas");
            e.HasKey(x => x.Id);

            e.Property(x => x.NamaFasilitas)
                .HasMaxLength(50)
                .IsRequired();

            e.Property(x => x.NamaFasilitasNormalized)
                .HasMaxLength(50)
                .IsRequired();

            e.HasIndex(x => x.NamaFasilitasNormalized)
                .IsUnique();
        });
    }
}