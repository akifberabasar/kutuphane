#  Kütüphane (Kitap Mağazası)

Vanilla HTML/CSS/JS frontend + .NET 8 Minimal API + EF Core + MSSQL backend.

## Yapı
```
kutuphane/
├── backend/        (.NET 8 Minimal API)
│   ├── Kutuphane.csproj
│   ├── Program.cs            -> tüm API endpoint'leri burada
│   ├── Kitap.cs              -> entity (POCO)
│   ├── KutuphaneContext.cs   -> DbContext + seed verisi
│   └── appsettings.json      -> MSSQL connection string
└── frontend/
    └── index.html            -> tek dosya, tüm UI + JS
