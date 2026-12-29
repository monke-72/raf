using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Raf.Models;

namespace Raf.Data;

public class RafDbContext : IdentityDbContext<Kullanici>
{
    public RafDbContext(DbContextOptions<RafDbContext> options) : base(options)
    {
    }

    public DbSet<Icerik> Icerikler => Set<Icerik>();
    public DbSet<Tur> Turler => Set<Tur>();
    public DbSet<IcerikTuru> IcerikTurleri => Set<IcerikTuru>();
    public DbSet<Inceleme> Incelemeler => Set<Inceleme>();
    public DbSet<Liste> Listeler => Set<Liste>();
    public DbSet<ListeOgesi> ListeOgeleri => Set<ListeOgesi>();
    public DbSet<Rapor> Raporlar => Set<Rapor>();
    public DbSet<Takip> Takipler => Set<Takip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kullanici>().ToTable("Kullanicilar");

        modelBuilder.Entity<Icerik>(e =>
        {
            e.Property(i => i.MedyaTuru).HasConversion<string>().HasMaxLength(10);
            e.Property(i => i.HariciKaynak).HasConversion<string>().HasMaxLength(10);

            e.HasIndex(i => new { i.HariciKaynak, i.HariciId }).IsUnique();
        });

        modelBuilder.Entity<Tur>()
            .HasIndex(t => t.Ad)
            .IsUnique();

        modelBuilder.Entity<IcerikTuru>(e =>
        {
            e.HasKey(it => new { it.IcerikId, it.TurId });

            e.HasOne(it => it.Icerik)
                .WithMany(i => i.IcerikTurleri)
                .HasForeignKey(it => it.IcerikId);

            e.HasOne(it => it.Tur)
                .WithMany(t => t.IcerikTurleri)
                .HasForeignKey(it => it.TurId);
        });

        modelBuilder.Entity<Inceleme>(e =>
        {
            e.HasIndex(i => new { i.KullaniciId, i.IcerikId }).IsUnique();

            e.HasOne(i => i.Kullanici)
                .WithMany(k => k.Incelemeler)
                .HasForeignKey(i => i.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(i => i.Icerik)
                .WithMany(ic => ic.Incelemeler)
                .HasForeignKey(i => i.IcerikId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Liste>(e =>
        {
            e.Property(l => l.Ad).HasMaxLength(100);
            e.Property(l => l.Aciklama).HasMaxLength(500);

            e.HasOne(l => l.Kullanici)
                .WithMany(k => k.Listeler)
                .HasForeignKey(l => l.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ListeOgesi>(e =>
        {
            e.HasKey(o => new { o.ListeId, o.IcerikId });
            e.Property(o => o.Not).HasMaxLength(300);

            e.HasOne(o => o.Liste)
                .WithMany(l => l.Ogeler)
                .HasForeignKey(o => o.ListeId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(o => o.Icerik)
                .WithMany()
                .HasForeignKey(o => o.IcerikId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Rapor>(e =>
        {
            e.Property(r => r.Sebep).HasMaxLength(300);
            e.Property(r => r.Durum).HasConversion<string>().HasMaxLength(10);

            e.HasIndex(r => new { r.IncelemeId, r.RaporlayanId }).IsUnique();

            e.HasOne(r => r.Inceleme)
                .WithMany()
                .HasForeignKey(r => r.IncelemeId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(r => r.Raporlayan)
                .WithMany()
                .HasForeignKey(r => r.RaporlayanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Takip>(e =>
        {
            e.HasKey(t => new { t.TakipEdenId, t.TakipEdilenId });

            e.HasOne(t => t.TakipEden)
                .WithMany(k => k.TakipEttikleri)
                .HasForeignKey(t => t.TakipEdenId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(t => t.TakipEdilen)
                .WithMany(k => k.Takipcileri)
                .HasForeignKey(t => t.TakipEdilenId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        SeedVerileri.Ekle(modelBuilder);
    }
}
