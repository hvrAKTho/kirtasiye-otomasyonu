# Kırtasiye Satış Otomasyonu

.NET 10, Windows Forms ve SQLite kullanılarak katmanlı mimari ile geliştirilmiş masaüstü kırtasiye satış, stok ve kasa otomasyonu.

## Özellikler

- **Hızlı Satış (POS):** Barkod okuyucu destekli sepet yönetimi, satış tamamlama ve iade işlemleri.
- **Ürün ve Kategori Yönetimi:** Ürün ekleme, düzenleme, listeleme ve kategori tanımlama.
- **Stok Takibi:** İşlem bütünlüğü (`IDbTransaction`) altında stok girişi, satışa bağlı otomatik stok düşümü ve kritik stok uyarıları.
- **Günlük Kasa ve Gider Yönetimi:** Günlük kasa raporu, ödeme türüne göre özetler ve kasa gider kayıtları.
- **Otomatik Veritabanı Kurulumu:** Uygulama ilk çalıştırıldığında SQLite veritabanı (`kirtasiye.db`) ve şeması otomatik olarak oluşturulur.

## Mimari ve Proje Yapısı

```text
Kirtasiye Otomasyonu.slnx
├── src/
│   ├── Kirtasiye.Core/       # Entity, DTO, Enum, Exception ve Interface tanımları
│   ├── Kirtasiye.Data/       # SQLite bağlantı fabrikası, şema ve Dapper repository katmanı
│   ├── Kirtasiye.Services/   # Satış, stok, kasa raporu, gider ve stok uyarı servisleri
│   └── Kirtasiye.UI/         # Windows Forms arayüzü ve Dependency Injection yapılandırması
└── tests/
    └── Kirtasiye.Tests/      # xUnit birim ve entegrasyon testleri
```

## Kullanılan Teknolojiler

- **.NET 10** (`net10.0` / `net10.0-windows`)
- **Windows Forms**
- **SQLite** (`Microsoft.Data.Sqlite`)
- **Dapper**
- **Microsoft.Extensions.DependencyInjection**
- **xUnit**

## Gereksinimler

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 (opsiyonel, WinForms Designer için)

## Kurulum ve Çalıştırma

Depoyu klonlayın:

```bash
git clone https://github.com/hvrAKTho/kirtasiye-otomasyonu.git
cd kirtasiye-otomasyonu
```

Uygulamayı CLI üzerinden çalıştırın:

```bash
dotnet run --project src/Kirtasiye.UI
```

Alternatif olarak `Kirtasiye Otomasyonu.slnx` çözüm dosyasını Visual Studio ile açıp `Kirtasiye.UI` projesini başlatabilirsiniz.

## Testleri Çalıştırma

```bash
dotnet test
```
