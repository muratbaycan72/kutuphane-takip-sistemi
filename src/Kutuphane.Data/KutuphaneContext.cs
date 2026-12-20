using Kutuphane.Core.Varliklar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kutuphane.Data;

public class KutuphaneContext(DbContextOptions<KutuphaneContext> secenekler) : DbContext(secenekler)
{
    public DbSet<Kitap> Kitaplar => Set<Kitap>();
    public DbSet<Yazar> Yazarlar => Set<Yazar>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Uye> Uyeler => Set<Uye>();
    public DbSet<Odunc> Oduncler => Set<Odunc>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Kategori>(e =>
        {
            e.Property(x => x.Ad).HasMaxLength(50);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        mb.Entity<Yazar>(e =>
        {
            e.Property(x => x.Ad).HasMaxLength(50);
            e.Property(x => x.Soyad).HasMaxLength(50);
        });

        // Table-per-hierarchy: üye türleri tek tabloda, "Tur" sütunuyla ayrılır.
        mb.Entity<Uye>(e =>
        {
            e.HasDiscriminator<string>("Tur")
                .HasValue<OgrenciUye>("Ogrenci")
                .HasValue<AkademisyenUye>("Akademisyen");
            e.Property(x => x.Numara).HasMaxLength(20);
            e.HasIndex(x => x.Numara).IsUnique();
        });

        mb.Entity<Kitap>(e =>
        {
            e.Property(x => x.Ad).HasMaxLength(150);
            e.Property(x => x.Isbn).HasMaxLength(13);
            e.HasIndex(x => x.Isbn).IsUnique();
            e.HasOne(x => x.Yazar).WithMany().HasForeignKey(x => x.YazarId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Kategori).WithMany().HasForeignKey(x => x.KategoriId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.Oduncler).WithOne(x => x.Kitap).HasForeignKey(x => x.KitapId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Odunc>(e =>
            e.HasOne(x => x.Uye).WithMany().HasForeignKey(x => x.UyeId).OnDelete(DeleteBehavior.Restrict));
    }
}

/// <summary>Her işlem için kısa ömürlü bir context üretir.</summary>
public class ContextFabrikasi(string baglantiDizesi) : IDbContextFactory<KutuphaneContext>
{
    private readonly DbContextOptions<KutuphaneContext> _secenekler =
        new DbContextOptionsBuilder<KutuphaneContext>().UseSqlite(baglantiDizesi).Options;

    public KutuphaneContext CreateDbContext() => new(_secenekler);
}

/// <summary>Yalnızca "dotnet ef" migration komutları kullanır.</summary>
public class TasarimZamaniFabrikasi : IDesignTimeDbContextFactory<KutuphaneContext>
{
    public KutuphaneContext CreateDbContext(string[] args) =>
        new ContextFabrikasi("Data Source=tasarim.db").CreateDbContext();
}
