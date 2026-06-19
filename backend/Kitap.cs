namespace Kutuphane;

// Veritabanındaki Kitaplar tablosuna karşılık gelen sade sınıf
public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Yazar { get; set; } = "";
    public decimal Fiyat { get; set; }
    public int Stok { get; set; }
    public string Kategori { get; set; } = "";
    public string KapakUrl { get; set; } = "";   // basit: dışarıdan resim linki
    public double Puan { get; set; }              // 0-5 arası yıldız
}
