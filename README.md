# MAUI Günlük Asistan — Haber · Hava · Döviz · Yapılacaklar

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)
![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-512BD4?logo=dotnet&logoColor=white)
![Firebase](https://img.shields.io/badge/Firebase-FFCA28?logo=firebase&logoColor=black)

**BSM322 Görsel Programlama — Ödev 3.** .NET MAUI ile geliştirilmiş, gerçek REST API'lerden veri çeken çok sayfalı mobil/masaüstü uygulaması. Firebase ile kullanıcı girişi ve bulutta senkronize yapılacaklar listesi içerir.

*Cross-platform .NET MAUI app consuming live REST APIs (news, weather, currency, gold prices) with Firebase authentication and a cloud-synced to-do list.*

## Özellikler
| Sayfa | Açıklama | Veri Kaynağı |
|---|---|---|
| Giriş / Kayıt | E-posta + şifre ile kimlik doğrulama | Firebase Authentication REST API |
| Haberler | Kategorili haber listesi (Manşet, Son Dakika, Gündem, Ekonomi, Spor) ve detay | TRT Haber RSS → rss2json |
| Hava Durumu | Şehir bazlı anlık hava | wttr.in JSON API |
| Döviz & Altın | Güncel kur ve altın fiyatları | Truncgil Finans, GenelPara |
| Yapılacaklar | Ekle / tamamla / sil, bulutta saklanır | Firebase Realtime Database |
| Ayarlar | Uygulama tercihleri | — |

## Mimari
```
Pages/     → XAML arayüz + code-behind (ContentPage)
Models/    → JSON yanıt modelleri (CurrencyResponse, WeatherResponse, RssResponse …)
Services/  → HttpClient tabanlı servis katmanı (API çağrıları, Firebase)
```
Arayüz ve veri erişimi ayrılmıştır; her sayfa yalnızca kendi servis sınıfını kullanır, veri `async/await` ile asenkron çekilir.

## Çalıştırma
```bash
dotnet workload install maui
dotnet build -t:Run -f net8.0-windows10.0.19041.0   # Windows
dotnet build -t:Run -f net8.0-android                # Android
```
Ya da `GorselOdev3.sln` dosyasını Visual Studio 2022 ile açıp çalıştırın.

> Firebase bağlantısı için `Services/FirebaseAuthService.cs` ve `Services/TodoFirebaseService.cs` içindeki proje bilgilerini kendi Firebase projenizle değiştirin.

---
Ahmet Furkan SAV · Bartın Üniversitesi Bilgisayar Mühendisliği
