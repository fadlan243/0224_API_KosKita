using KosKita.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KosKita.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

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

        mb.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Nama).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.PasswordHash).HasMaxLength(255);
            e.Property(x => x.Role).HasMaxLength(20);
        });

        mb.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).HasColumnType("TEXT");
            e.HasOne(x => x.User).WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Kamar>(e =>
        {
            e.ToTable("Kamar");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.NomorKamar).IsUnique();
            e.Property(x => x.NomorKamar).HasMaxLength(20);
            e.Property(x => x.Tipe).HasMaxLength(50);
            e.Property(x => x.HargaPerBulan).HasColumnType("decimal(12,2)");
            e.Property(x => x.Status).HasMaxLength(20);
            e.Property(x => x.FotoPath).HasMaxLength(255);
        });

        mb.Entity<Penghuni>(e =>
        {
            e.ToTable("Penghuni");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId).IsUnique();
            e.Property(x => x.NamaLengkap).HasMaxLength(100);
            e.Property(x => x.NoHp).HasMaxLength(20);
            e.Property(x => x.Status).HasMaxLength(20);
            e.HasOne(x => x.User).WithMany(x => x.DataPenghuni)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Kamar).WithMany(x => x.Penghuni)
                .HasForeignKey(x => x.KamarId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Pembayaran>(e =>
        {
            e.ToTable("Pembayaran");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PenghuniId, x.Bulan, x.Tahun }).IsUnique();
            e.Property(x => x.Jumlah).HasColumnType("decimal(12,2)");
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.BuktiPath).HasMaxLength(255);
            e.HasOne(x => x.Penghuni).WithMany(x => x.Pembayaran)
                .HasForeignKey(x => x.PenghuniId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Keluhan>(e =>
        {
            e.ToTable("Keluhan");
            e.HasKey(x => x.Id);
            e.Property(x => x.Judul).HasMaxLength(150);
            e.Property(x => x.Isi).HasColumnType("TEXT");
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.Tanggapan).HasColumnType("TEXT");
            e.HasOne(x => x.Penghuni).WithMany(x => x.Keluhan)
                .HasForeignKey(x => x.PenghuniId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Pengumuman>(e =>
        {
            e.ToTable("Pengumuman");
            e.HasKey(x => x.Id);
            e.Property(x => x.Judul).HasMaxLength(150);
            e.Property(x => x.Isi).HasColumnType("TEXT");
            e.HasOne(x => x.User).WithMany(x => x.PengumumanDibuat)
                .HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });
    }
}