# YMH219 - LLM ile Sohbet Botu (Chatbot)

Bir büyük dil modeline (LLM) bağlanıp kullanıcıyla sohbet eden bir Windows Forms uygulaması. Konuşma geçmişi tutulur ve her mesajda modele gönderilir. Böylece bot önceki mesajların bağlamını korur; örneğin sohbetin başında söylenen adı sonra hatırlar. İstek beklenirken arayüz donmaz.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 9

## Kullanılan teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Net.Http.HttpClient`: modele JSON gövdeli **POST** isteği
- `async` / `await`, `CancellationToken`: asenkron istek ve iptal
- `System.Text.Json`: istek gövdesini serileştirme, cevabı (`JsonDocument`) ve kayıtlı sohbetleri çözümleme
- **Ek NuGet paketi yok.** Kullanılan kütüphanelerin hepsi .NET 10 ile birlikte gelir.

### Model: Google Gemini API (bulut)

Bulut tabanlı **Google Gemini API** seçildi. Varsayılan model `gemini-3.5-flash-lite`; Ayarlar penceresinden değiştirilebilir.

- İstek: `POST https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent`
- Anahtar adreste değil, `x-goog-api-key` başlığında gönderilir.
- Gövde, konuşma geçmişinin tamamını ve botun rolünü (sistem talimatı) içerir:

  ```json
  {
    "systemInstruction": { "parts": [ { "text": "Sen bir C# ders asistanısın..." } ] },
    "contents": [
      { "role": "user",  "parts": [ { "text": "Benim adım Ethem" } ] },
      { "role": "model", "parts": [ { "text": "Memnun oldum Ethem!" } ] },
      { "role": "user",  "parts": [ { "text": "Adım neydi?" } ] }
    ]
  }
  ```

**API anahtarı güvenliği:** Anahtar kaynak kodda veya repoda **yoktur**. Uygulamadaki **Ayarlar** penceresinden girilir ve yalnızca kullanıcının bilgisayarında `%LocalAppData%\YMH219-Chatbot\ayarlar.json` dosyasına kaydedilir. Alternatif olarak `GEMINI_API_KEY` ortam değişkeni de kullanılabilir. `.gitignore` anahtar dosyalarını ayrıca hariç tutar.

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ethem8/YMH219-Chatbot.git`
2. `YMH219-Chatbot.sln` dosyasını Visual Studio 2026 ile (.NET 10 SDK gerekir) açın.
3. **F5** ile çalıştırın. İnternet bağlantısı gerekir.
4. [Google AI Studio](https://aistudio.google.com/apikey) üzerinden ücretsiz bir Gemini API anahtarı alın.
5. Uygulamada sağ üstteki **⚙ Ayarlar** butonuna basın, anahtarı yapıştırıp **Kaydet**'e basın.

Komut satırından: `dotnet run --project Chatbot`

## Özellikler

- Mesaj yazıp **Gönder** veya **Enter** ile gönderme (**Shift+Enter** yeni satır). Botun yanıtı renkli sohbet alanında görünür.
- **Konuşma geçmişi:** Bot önceki mesajları hatırlar. Çok uzun sohbetlerde son 40 mesaj gönderilir.
- İstek sürerken bekleme çubuğu döner, arayüz donmaz. **İptal** butonu isteği durdurur.
- Durum çubuğunda geçmişteki mesaj sayısı ve kullanılan model görünür.
- *(İsteğe bağlı)* **Bot rolü (sistem talimatı):** Genel asistan, C# ders asistanı, İngilizce öğretmeni, Kısa ve öz.
- *(İsteğe bağlı)* **Model seçimi:** Ayarlar penceresinden.
- *(İsteğe bağlı)* **Sohbeti kaydetme/açma:** `.json` olarak kaydedilen sohbet sonra açılıp kaldığı yerden sürdürülebilir; `.txt` olarak dışa da aktarılabilir.
- *(İsteğe bağlı)* **Geçmişi temizleme:** **＋ Yeni sohbet** butonu (onay sorulur) veya sohbet kutusuna `/temizle` yazmak.

**Hata yönetimi ve kullanıcı geri bildirimi**

Aşağıdaki durumlarda uygulama kapanmaz. Sohbet alanında kırmızı, anlaşılır bir uyarı gösterilir. Gönderilemeyen mesaj kutuda kalır ve geçmişe eklenmez; kullanıcı aynı mesajı tekrar gönderebilir.

| Durum | Mesaj |
|---|---|
| İnternet yok / servise ulaşılamıyor (`HttpRequestException`) | "Gemini servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." |
| 60 saniyede cevap gelmedi (zaman aşımı) | "Gemini zamanında yanıt vermedi..." |
| Servis geçici olarak yoğun (HTTP 500/502/503/504) | Önce otomatik olarak 2 kez yeniden denenir, olmazsa "Gemini servisi şu an yoğun..." |
| Kullanım sınırı (HTTP 429) | "Gemini kullanım sınırına ulaşıldı..." |
| Anahtar yok veya geçersiz | "Gemini API anahtarı girilmemiş / geçersiz..." |
| Model adı yanlış (HTTP 404) | "Seçilen model bulunamadı..." |
| Bozuk JSON cevabı, güvenlik filtresi, boş yanıt | İlgili açıklayıcı mesaj |
| Boş mesaj, 4000 karakteri aşan mesaj | Girdi doğrulama mesajı |
| Bozuk veya yanlış sohbet dosyası açılırsa | "Dosya bir sohbet kaydı değil veya bozuk." |

## Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `Services/ChatServisi` | Sohbet mantığı: geçmişi tutar, mesajı modele gönderir, yanıtı geçmişe ekler. Başarısız istekte kullanıcı mesajını geri alır. Hangi modelin kullanıldığını bilmez. |
| `Services/ILlmSaglayici` | Dil modeli servislerinin ortak arayüzü: `YanitAlAsync(sistemTalimati, gecmis, iptal)` |
| `Services/GeminiSaglayici` | Gemini API'ye istek atar, JSON'u hazırlar ve çözümler, HTTP hatalarını `ChatHatasi`'na çevirir. Tek bir `HttpClient` örneği paylaşılır. |
| `Services/AnahtarsizSaglayici` | Anahtar girilmemişken kullanılan sağlayıcı (Null Object deseni). Mesaj gönderilince anlaşılır hata verir. |
| `Services/ChatHatasi` | Kullanıcıya gösterilebilecek sohbet hatası (özel exception) |
| `Services/Ayarlar` | API anahtarı ve model; `%LocalAppData%` altındaki JSON dosyasında saklanır |
| `Services/SohbetDeposu` | Sohbeti `.json`/`.txt` dosyasına kaydeder ve `.json`'dan geri yükler |
| `Models/Mesaj`, `MesajRolu` | Tek bir mesaj (kullanıcı/bot, metin, zaman). Oluşturulduktan sonra değiştirilemez. |
| `Models/BotRolu` | Botun rolü ve modele gönderilen sistem talimatı; hazır roller listesi |
| `MainForm`, `AyarlarForm` | Arayüz. `ChatServisi`'ni kullanır; sağlayıcı değiştirilince (ör. yerel Ollama) form değişmez. |

## Ekran görüntüleri

| Sohbet (bağlam korunuyor) | İnternet yokken hata mesajı |
|---|---|
| ![Sohbet](screenshots/sohbet.png) | ![Hata](screenshots/hata.png) |

## Bilinen sınırlamalar / geliştirme notları

- Gemini'nin ücretsiz kullanımında dakika/gün başına istek sınırı vardır; yoğun saatlerde servis geçici olarak yanıt vermeyebilir.
- Yanıt tek parça gelir (akış/streaming yok); uzun yanıtlarda birkaç saniye beklenir.
- Uygulama kapatılınca geçmiş silinir; saklamak için **Kaydet** kullanılmalıdır.
- Yerel model (ör. Ollama) desteği eklenmedi; `ILlmSaglayici` arayüzünü uygulayan yeni bir sınıfla eklenebilir.
- Bot yanıtındaki Markdown işaretleri (`**kalın**` gibi) düz metin olarak görünür.

## Öğrenci

**İbrahim Ethem Erkan** · 240541010
