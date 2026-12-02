# BlogApp

ASP.NET Core MVC ve Entity Framework Core (SQLite) ile geliştirilmiş basit bir blog uygulaması.

## Özellikler

- Post listeleme, detay sayfası ve etikete göre filtreleme
- Cookie tabanlı kullanıcı girişi / kayıt
- Post oluşturma ve düzenleme, post etiketlerinin güncellenmesi
- Postlara yorum yapma
- Kullanıcı profil sayfası
- View Component'ler (son postlar, etiket menüsü)

## Teknolojiler

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core 8 + SQLite
- Bootstrap 5 & Bootstrap Icons (LibMan ile)

## Kurulum

```bash
git clone <repo-adresi>
cd BlogApp/BlogApp

# Client-side kütüphaneleri (bootstrap) indir
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman restore

# Uygulamayı çalıştır
dotnet run
```

Uygulama ilk çalıştığında `blog.db` SQLite veritabanı migration'lardan otomatik olarak oluşturulur ve test verileriyle doldurulur (`Data/Concrete/EfCore/SeedData.cs`).

## Proje Yapısı

```
BlogApp/
├── Controllers/      # Posts, Users controller'ları
├── Data/             # Repository arayüzleri ve EF Core implementasyonları
├── Entity/           # Post, Tag, Comment, User entity'leri
├── Migrations/       # EF Core migration'ları
├── Models/           # View modelleri
├── ViewComponents/   # NewPosts, TagsMenu
├── Views/            # Razor view'ları
└── wwwroot/          # Statik dosyalar (css, img, js)
```
