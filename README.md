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

1. SQL Server'da `veritabani.sql` dosyasını çalıştır. `KütüphaneDB` veritabanını, tabloları ve deneme yöneticisini (`admin` / `1234`) oluşturur.
2. `App.config` içindeki `Data Source` değerini kendi SQL Server adınla değiştir. Bütün ekranlar bağlantıyı buradan okur.
3. `KütüphaneOtomasyonu.slnx` dosyasını Visual Studio ile açıp çalıştır.
