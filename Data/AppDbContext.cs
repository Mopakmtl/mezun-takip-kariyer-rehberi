using Microsoft.EntityFrameworkCore;
using MezunTakip.Models;

namespace MezunTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<MezunProfil> MezunProfiller { get; set; }
    public DbSet<IlanKategori> IlanKategoriler { get; set; }
    public DbSet<IsIlani> IsIlanlari { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MezunProfil>()
            .HasIndex(m => m.KullaniciId)
            .IsUnique();

        modelBuilder.Entity<MezunProfil>()
            .HasOne(m => m.Kullanici)
            .WithMany()
            .HasForeignKey(m => m.KullaniciId);

        modelBuilder.Entity<IsIlani>()
            .HasOne(i => i.Kategori)
            .WithMany(k => k.IsIlanlari)
            .HasForeignKey(i => i.KategoriId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IsIlani>()
            .HasOne(i => i.Kullanici)
            .WithMany()
            .HasForeignKey(i => i.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
