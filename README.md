# 📺 Patikaflix Diziler Platformu

Bu proje, kullanıcıdan dizi bilgilerini alarak bir liste oluşturan ve LINQ kullanarak komedi dizilerini filtreleyen bir C# Console uygulamasıdır. Komedi dizileri ayrı bir sınıfla temsil edilir ve sıralı şekilde ekrana yazdırılır.

## 🎯 Proje Amacı

- Kullanıcıdan veri alma pratiği
- LINQ ile filtreleme ve sıralama işlemleri
- Nesne tabanlı programlama yaklaşımı
- Console ekranı üzerinden etkileşimli veri girişi

## 🛠️ Teknolojiler

- C# Programlama Dili
- .NET Core Console App
- Visual Studio IDE

## 🚀 Kurulum ve Çalıştırma

1. Visual Studio'da yeni bir **Console App (.NET Core)** projesi oluştur.
2. `Program.cs` dosyasına tam kodu yapıştır.
3. Projeyi çalıştırmak için **F5** tuşuna bas.
4. Console ekranında dizi bilgilerini girerek listeyi oluştur.
5. Komedi dizileri filtrelenip sıralı şekilde ekrana yazdırılır.

## 📋 Özellikler

- Kullanıcıdan dizi bilgilerini alma:
  - Dizi Adı
  - Yapım Yılı
  - Türü
  - Yayınlanmaya Başlama Yılı
  - Yönetmen
  - Yayınlandığı İlk Platform
- Komedi dizilerini filtreleme
- Yeni bir `KomediDizi` sınıfı ile sadeleştirilmiş liste oluşturma
- Dizi adı ve yönetmen adına göre sıralama
- Console ekranında detaylı çıktı üretme

## 🧪 Örnek Çıktı

```text
📺 Patikaflix Diziler Platformu

Dizi Adı: Avrupa Yakası
Yapım Yılı: 2004
Türü: Komedi
Yayınlanmaya Başlama Yılı: 2004
Yönetmen: Yüksel Aksu
Yayınlandığı İlk Platform: Kanal D
Yeni bir dizi eklemek ister misiniz? (E/H): H

🎭 Komedi Dizileri Listesi:
- Dizi Adı: Avrupa Yakası
  Türü: Komedi
  Yönetmen: Yüksel Aksu
