<<<<<<< HEAD
# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

Bu proje, YMH 219 Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms üzerinde OpenCV tabanlı yüz algılama ve yerel örnek küme üzerinden temel yüz tanıma demonstrasyonu sunan bir masaüstü uygulamasıdır.

## Kullanılan Teknolojiler ve NuGet Paketleri
* C# / .NET / Windows Forms (Visual Studio)
* `OpenCvSharp4`
* `OpenCvSharp4.runtime.win`
* `OpenCvSharp4.Extensions`
* Haar Cascade yüz algılama modeli (`haarcascade_frontalface_default.xml`) ve LBPH yüz tanıma yaklaşımı

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarına klonla veya indir (`YMH219-FaceRecognition`).
2. Çözümü (`.sln` / `.slnx`) Visual Studio ile aç.
3. NuGet paketlerinin geri yüklendiğinden (`OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`) emin ol.
4. `models/haarcascade_frontalface_default.xml` dosyasının çıkış dizinine kopyalandığını kontrol et ve projeyi derleyip (`Ctrl + Shift + B`) çalıştır (`F5`).

## Uygulamanın Temel Özellikleri
* Kamera akışından veya seçilen resim dosyasından görüntü gösterimi (`PictureBox`)
* Algılanan yüz bölgelerinin dikdörtgen ile işaretlenmesi
* Yerel örnek klasörleri üzerinden eğitim ve tahmin edilen etiket ile güven skorunun arayüzde gösterilmesi
* Kamera Başlat/Durdur ve Görüntü Seç kontrolleri
* Model veya kamera bulunamadığında kullanıcıya hata bildirimi

## Ekran Görüntüleri
![baslama-ekrani](screenshots/baslama-ekrani.png)
![goruntu-sec](screenshots/goruntu-sec.png)
![kamera-baslat](screenshots/kamera-baslat.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Tanıma yalnızca ders kapsamında oluşturulan küçük yerel/gönüllü örneklerle ve temel düzeyde çalışır.
* Farklı ışık koşulları, kamera açıları ve sınırlı örnek sayısı güven skorunu ve tanıma doğruluğunu etkileyebilir.
* İleride çoklu yüz etiketleme, algılanan yüzleri kaydetme veya arayüz üzerinden örnek ekleme gibi geliştirmeler yapılabilir.

## Öğrenci Bilgileri
* **Ad Soyad:** Pelinay Koşan
* **Öğrenci Numarası:** 250542002
=======
# YMH219-FaceRecognition
>>>>>>> c3495a4e63556bb1d2e18729aad0868a1e9b6ce5
