# Trendyol Tarzı Kütüphane (Kitap Mağazası)

Vanilla HTML/CSS/JS frontend + .NET 8 Minimal API + EF Core + MSSQL backend.

## Yapı
```
trendyol-kutuphane/
├── backend/        (.NET 8 Minimal API)
│   ├── Kutuphane.csproj
│   ├── Program.cs            -> tüm API endpoint'leri burada
│   ├── Kitap.cs              -> entity (POCO)
│   ├── KutuphaneContext.cs   -> DbContext + seed verisi
│   └── appsettings.json      -> MSSQL connection string
└── frontend/
    └── index.html            -> tek dosya, tüm UI + JS
```

## 1) Backend'i Çalıştır

`backend` klasöründe terminal aç:

```bash
# EF Core CLI yoksa (bir kerelik):
dotnet tool install --global dotnet-ef

# Migration oluştur + veritabanını kur
dotnet ef migrations add Ilk
dotnet ef database update

# API'yi başlat
dotnet run
```

API varsayılan olarak `http://localhost:5000` üzerinde çalışır.
(Port farklıysa `Properties/launchSettings.json` veya konsol çıktısına bak,
ve `frontend/index.html` içindeki `API` değişkenini güncelle.)

### Connection String
`appsettings.json` içindeki bağlantı KutuphaneDB'deki düzenle aynı:
```
Server=localhost\SQLEXPRESS;Database=TrendyolKutuphane;Trusted_Connection=True;TrustServerCertificate=True;
```
LocalDB kullanıyorsan: `Server=(localdb)\mssqllocaldb;...`

## 2) Frontend'i Aç
`frontend/index.html` dosyasını çift tıkla (veya VS Code Live Server ile aç).
Backend açıkken kitaplar otomatik yüklenir.

## API Endpoint'leri
| Metod  | Yol                          | Açıklama                       |
|--------|------------------------------|--------------------------------|
| GET    | /api/kitaplar?ara=&kategori= | Liste (arama + filtre)         |
| GET    | /api/kitaplar/{id}           | Tek kitap                      |
| POST   | /api/kitaplar                | Yeni kitap ekle                |
| POST   | /api/kitaplar/{id}/satin-al  | Sepete ekle (stoktan 1 düşer)  |
| DELETE | /api/kitaplar/{id}           | Sil                            |
```
