# VibeMap

VibeMap, kullanıcıların ruh haline göre **film, dizi, oyun ve müzik** önerileri sunan C# (.NET Framework 4.7.2) tabanlı bir masaüstü uygulamasıdır.

## Özellikler
- Kullanıcı giriş / kayıt sistemi (salt'lı PBKDF2 şifre güvenliği, eski SHA-256 hesaplarla geriye uyumlu)
- **4 Kategori:** Film, Dizi, Oyun ve **Müzik**
- **Yapay Zeka Destekli Öneri:** Google Gemini veya OpenAI API anahtarı girildiğinde ruh hali ve serbest metin notunu analiz ederek öneri üretir (anahtar yoksa yerel akıllı öneri motoruna düşer)
- **Platform Entegrasyonları:**
  - **Oyunlar → Steam:** Canlı Steam Store Search API (API anahtarı gerektirmez)
  - **Müzik → Spotify:** Spotify Web API (anahtar yoksa iTunes Search API ile canlı şarkı/kapak + Spotify arama linki)
  - **Film & Diziler → Netflix:** TMDB API (`watch_region=TR`, Netflix Türkiye filtresi) ile canlı içerik veya yerel Netflix kataloğu + Netflix arama linki
- SQLite veritabanı (`UserStore.db` ve `CatalogStore.db`)
- Liste yönetimi (`Aktivite Geçmişi`, `Daha Sonra`, `Çöp`) ve keşfet kataloğu
- **PDF Rapor Çıktısı** (DevExpress Printing)
- Koyu / Açık tema desteği

## API Anahtarlarını Ayarlama
Uygulama içindeki **Ayarlar > API Ayarları (AI/Spotify)** ekranından veya `App.config` dosyasından şu anahtarları girebilirsiniz:
- `GeminiApiKey` / `OpenAiApiKey`
- `SpotifyClientId` / `SpotifyClientSecret`
- `TmdbApiKey`

Steam entegrasyonu API anahtarı gerektirmez.

## Teknolojiler
- C# (.NET Framework 4.7.2, Windows Forms)
- DevExpress v24.1
- SQLite & Newtonsoft.Json
- Steam, Spotify, TMDB (Netflix TR), Gemini / OpenAI API

## Ekran Görüntüleri
![VibeMap Ana Ekran](main.png)
![VibeMap Giriş](login.png)

## Kurulum
1. Projeyi klonla
2. Visual Studio ile aç (`VibeMap.sln`)
3. Build & Run
