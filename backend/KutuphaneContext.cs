using Microsoft.EntityFrameworkCore;

namespace Kutuphane;

// KutuphaneDB projesindeki KutuphaneContext ile aynı mantık:
// tek DbSet, tek tablo. Code-First.
public class KutuphaneContext : DbContext
{
    public KutuphaneContext(DbContextOptions<KutuphaneContext> options) : base(options) { }

    public DbSet<Kitap> Kitaplar => Set<Kitap>();

    // Veritabanı boşsa başlangıç verisi ekleyelim (seed)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kitap>().HasData(
            new Kitap { Id = 1, Ad = "Suç ve Ceza", Yazar = "Dostoyevski", Fiyat = 145.50m, Stok = 12, Kategori = "Roman", Puan = 4.8, KapakUrl = "" },
            new Kitap { Id = 2, Ad = "Sefiller", Yazar = "Victor Hugo", Fiyat = 189.90m, Stok = 7, Kategori = "Roman", Puan = 4.7, KapakUrl = "" },
            new Kitap { Id = 3, Ad = "1984", Yazar = "George Orwell", Fiyat = 98.00m, Stok = 25, Kategori = "Distopya", Puan = 4.9, KapakUrl = "" },
            new Kitap { Id = 4, Ad = "Kürk Mantolu Madonna", Yazar = "Sabahattin Ali", Fiyat = 75.25m, Stok = 0, Kategori = "Roman", Puan = 4.6, KapakUrl = "" },
            new Kitap { Id = 5, Ad = "Sapiens", Yazar = "Yuval Noah Harari", Fiyat = 210.00m, Stok = 9, Kategori = "Tarih", Puan = 4.5, KapakUrl = "" },
            new Kitap { Id = 6, Ad = "Simyacı", Yazar = "Paulo Coelho", Fiyat = 89.90m, Stok = 18, Kategori = "Roman", Puan = 4.3, KapakUrl = "" }
        );
    }
}
