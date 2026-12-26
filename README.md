# Kütüphane Otomasyonu

C# Windows Forms ve MSSQL ile hazırladığım kütüphane otomasyon sistemi.

## Özellikler

- Kayıt olma ve giriş
- Yönetici ve kullanıcı için ayrı ekranlar
- Yönetici ekranından kitap yönetimi
- Kitap ödünç alma ve iade etme

## Gereksinimler

- Visual Studio ve .NET Framework 4.7.2
- SQL Server (Express yeterli)

## Çalıştırma

1. SQL Server'da `KütüphaneDB` adında bir veritabanı oluştur. Uygulama `Users` ve `Books` tablolarını kullanır, kolonları `KütüphaneOtomasyonu/KütüphaneDBDataSet.xsd` dosyasında görebilirsin. Depoda hazır bir SQL betiği yok.
2. `App.config` içindeki ve formlardaki `SqlConnection` satırlarındaki sunucu adını kendi SQL Server adınla değiştir.
3. `KütüphaneOtomasyonu.slnx` dosyasını Visual Studio ile açıp çalıştır.
