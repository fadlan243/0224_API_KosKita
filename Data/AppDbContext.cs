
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

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // =========================
        // USERS
        // =========================
        mb.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);

            e.Property(x => x.Nama)
                .HasMaxLength(100)
                .IsRequired();

            e.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            e.Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            e.Property(x => x.Role)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasIndex(x => x.Email)
                .IsUnique()
                .HasDatabaseName("UQ_Users_Email");
        });

        // =========================
        // REFRESH TOKENS
        // =========================
        mb.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasKey(x => x.Id);

            e.Property(x => x.Token)
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.ExpiredAt)
                .HasColumnType("datetime")
                .IsRequired();

            e.Property(x => x.IsRevoked)
                .HasDefaultValue(false);

            e.HasIndex(x => x.Token)
                .HasDatabaseName("IX_RefreshTokens_Token");

            e.HasIndex(x => x.UserId)
                .HasDatabaseName("IX_RefreshTokens_UserId");

            e.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        // =========================
        // KAMAR
        // =========================
        mb.Entity<Kamar>(e =>
        {
            e.ToTable("Kamar");
            e.HasKey(x => x.Id);

            e.Property(x => x.NomorKamar)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.Tipe)
                .HasMaxLength(50)
                .IsRequired();

            e.Property(x => x.HargaPerBulan)
                .HasColumnType("decimal(12,2)");

            e.Property(x => x.Fasilitas)
                .HasColumnType("text");

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Kosong")
                .IsRequired();

            e.Property(x => x.FotoPath)
                .HasMaxLength(255);

            e.HasIndex(x => x.NomorKamar)
                .IsUnique()
                .HasDatabaseName("UQ_Kamar_NomorKamar");
        });

        // =========================
        // PENGHUNI
        // =========================
        mb.Entity<Penghuni>(e =>
        {
            e.ToTable("Penghuni");
            e.HasKey(x => x.Id);

            e.Property(x => x.NamaLengkap)
                .HasMaxLength(100)
                .IsRequired();

            e.Property(x => x.NoHp)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.TanggalMasuk)
                .HasColumnType("date");

            e.Property(x => x.TanggalKeluar)
                .HasColumnType("date");

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Aktif")
                .IsRequired();

            e.HasIndex(x => x.UserId)
                .IsUnique()
                .HasDatabaseName("UQ_Penghuni_UserId");

            e.HasIndex(x => x.KamarId)
                .HasDatabaseName("IX_Penghuni_KamarId");

            e.HasOne(x => x.User)
                .WithMany(x => x.DataPenghuni)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Penghuni_Users");

            e.HasOne(x => x.Kamar)
                .WithMany(x => x.Penghuni)
                .HasForeignKey(x => x.KamarId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Penghuni_Kamar");
        });

        // =========================
        // PEMBAYARAN
        // =========================
        mb.Entity<Pembayaran>(e =>
        {
            e.ToTable("Pembayaran");
            e.HasKey(x => x.Id);

            e.Property(x => x.Jumlah)
                .HasColumnType("decimal(12,2)");

            e.Property(x => x.TanggalBayar)
                .HasColumnType("datetime");

            e.Property(x => x.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Belum")
                .IsRequired();

            e.Property(x => x.BuktiPath)
                .HasMaxLength(255);

            e.Property(x => x.AlasanPenolakan)
                .HasMaxLength(500);

            e.HasIndex(x => new
                {
                    x.PenghuniId,
                    x.Bulan,
                    x.Tahun
                })
                .IsUnique()
                .HasDatabaseName("UQ_Pembayaran_Periode");

            e.HasOne(x => x.Penghuni)
                .WithMany(x => x.Pembayaran)
                .HasForeignKey(x => x.PenghuniId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Pembayaran_Penghuni");
        });

        // =========================
        // KELUHAN
        // =========================
        mb.Entity<Keluhan>(e =>
        {
            e.ToTable("Keluhan");
            e.HasKey(x => x.Id);

            e.Property(x => x.Judul)
                .HasMaxLength(150)
                .IsRequired();

            e.Property(x => x.Isi)
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Baru")
                .IsRequired();

            e.Property(x => x.Tanggapan)
                .HasColumnType("text");

            e.Property(x => x.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasIndex(x => x.PenghuniId)
                .HasDatabaseName("IX_Keluhan_PenghuniId");

            e.HasOne(x => x.Penghuni)
                .WithMany(x => x.Keluhan)
                .HasForeignKey(x => x.PenghuniId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Keluhan_Penghuni");
        });

        // =========================
        // PENGUMUMAN
        // =========================
        mb.Entity<Pengumuman>(e =>
        {
            e.ToTable("Pengumuman");
            e.HasKey(x => x.Id);

            e.Property(x => x.Judul)
                .HasMaxLength(150)
                .IsRequired();

            e.Property(x => x.Isi)
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasIndex(x => x.CreatedBy)
                .HasDatabaseName("IX_Pengumuman_CreatedBy");

            e.HasOne(x => x.User)
                .WithMany(x => x.PengumumanDibuat)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Pengumuman_Users");
        });

    }
}
