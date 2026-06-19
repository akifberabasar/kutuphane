using Microsoft.EntityFrameworkCore;
using Kutuphane;

var builder = WebApplication.CreateBuilder(args);

// MSSQL bağlantısı (KutuphaneDB'deki gibi LocalDB/SQLEXPRESS)
builder.Services.AddDbContext<KutuphaneContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Db")));

// Frontend'in (file:// veya Live Server) API'ye erişebilmesi için CORS
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

// --- Endpoint'ler ---

// Tüm kitaplar (opsiyonel arama + kategori filtresi)
app.MapGet("/api/kitaplar", async (KutuphaneContext db, string? ara, string? kategori) =>
{
    var q = db.Kitaplar.AsQueryable();

    if (!string.IsNullOrWhiteSpace(ara))
        q = q.Where(k => k.Ad.Contains(ara) || k.Yazar.Contains(ara));

    if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Tümü")
        q = q.Where(k => k.Kategori == kategori);

    return await q.ToListAsync();
});

// Tek kitap
app.MapGet("/api/kitaplar/{id}", async (KutuphaneContext db, int id) =>
    await db.Kitaplar.FindAsync(id) is Kitap k ? Results.Ok(k) : Results.NotFound());

// Yeni kitap ekle
app.MapPost("/api/kitaplar", async (KutuphaneContext db, Kitap kitap) =>
{
    db.Kitaplar.Add(kitap);
    await db.SaveChangesAsync();
    return Results.Created($"/api/kitaplar/{kitap.Id}", kitap);
});

// Kitap güncelle (admin panelinden düzenleme)
app.MapPut("/api/kitaplar/{id}", async (KutuphaneContext db, int id, Kitap guncel) =>
{
    var k = await db.Kitaplar.FindAsync(id);
    if (k is null) return Results.NotFound();

    k.Ad = guncel.Ad;
    k.Yazar = guncel.Yazar;
    k.Fiyat = guncel.Fiyat;
    k.Stok = guncel.Stok;
    k.Kategori = guncel.Kategori;
    k.Puan = guncel.Puan;

    await db.SaveChangesAsync();
    return Results.Ok(k);
});

// Sepete ekleme = stoktan 1 düş (basit simülasyon)
app.MapPost("/api/kitaplar/{id}/satin-al", async (KutuphaneContext db, int id) =>
{
    var k = await db.Kitaplar.FindAsync(id);
    if (k is null) return Results.NotFound();
    if (k.Stok <= 0) return Results.BadRequest("Stokta yok");
    k.Stok--;
    await db.SaveChangesAsync();
    return Results.Ok(k);
});

// Kitap sil
app.MapDelete("/api/kitaplar/{id}", async (KutuphaneContext db, int id) =>
{
    var k = await db.Kitaplar.FindAsync(id);
    if (k is null) return Results.NotFound();
    db.Kitaplar.Remove(k);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
