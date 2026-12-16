using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Google Gemini API (bulut) ile sohbet. generateContent uç noktasına POST isteği atılır;
    /// anahtar adreste değil "x-goog-api-key" başlığında gönderilir.
    /// Örnek gövde: { "systemInstruction": {...}, "contents": [ { "role": "user", "parts": [ { "text": "Merhaba" } ] } ] }
    /// </summary>
    public class GeminiSaglayici : ILlmSaglayici
    {
        // HttpClient her istekte yeniden oluşturulmamalı (soket tükenmesi); tek örnek paylaşılır.
        private static readonly HttpClient Istemci = new HttpClient
        {
            BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/"),
            Timeout = TimeSpan.FromSeconds(60)
        };

        // Servis geçici olarak yoğunsa (503 vb.) bu kadar bekleyip yeniden denenir.
        private static readonly int[] YenidenDenemeBeklemeleri = { 1500, 4000 };

        private readonly string apiAnahtari;
        private readonly string model;

        public GeminiSaglayici(string apiAnahtari, string model)
        {
            if (string.IsNullOrWhiteSpace(apiAnahtari))
            {
                throw new ChatHatasi("Gemini API anahtarı girilmemiş. Ayarlar penceresinden anahtarınızı ekleyin.");
            }

            this.apiAnahtari = apiAnahtari.Trim();
            this.model = string.IsNullOrWhiteSpace(model) ? Ayarlar.VarsayilanModel : model.Trim();
        }

        public string Ad
        {
            get { return "Gemini · " + model; }
        }

        public async Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<Mesaj> gecmis, CancellationToken iptal)
        {
            string govde = GovdeOlustur(sistemTalimati, gecmis);

            for (int deneme = 0; ; deneme++)
            {
                try
                {
                    return await TekIstekAsync(govde, iptal);
                }
                catch (GeciciHata) when (deneme < YenidenDenemeBeklemeleri.Length)
                {
                    await Task.Delay(YenidenDenemeBeklemeleri[deneme], iptal);
                }
                catch (GeciciHata ex)
                {
                    throw new ChatHatasi("Gemini servisi şu an yoğun (HTTP " + ex.Kod + "). Biraz sonra tekrar deneyin.", ex);
                }
            }
        }

        private async Task<string> TekIstekAsync(string govde, CancellationToken iptal)
        {
            string json;
            try
            {
                using (var istek = new HttpRequestMessage(HttpMethod.Post, "models/" + Uri.EscapeDataString(model) + ":generateContent"))
                {
                    istek.Headers.Add("x-goog-api-key", apiAnahtari);
                    istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

                    using (HttpResponseMessage cevap = await Istemci.SendAsync(istek, iptal))
                    {
                        json = await cevap.Content.ReadAsStringAsync(iptal);
                        if (!cevap.IsSuccessStatusCode)
                        {
                            HttpHatasiniCevir(cevap.StatusCode, json);
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw; // Kullanıcı "İptal"e bastı; form bunu ayrıca ele alır.
            }
            catch (TaskCanceledException ex)
            {
                // Kullanıcı iptal etmediyse TaskCanceledException zaman aşımı demektir.
                throw new ChatHatasi("Gemini zamanında yanıt vermedi. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Gemini servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            return YanitiCozumle(json);
        }

        /// <summary>Konuşma geçmişini Gemini'nin beklediği JSON gövdesine çevirir (System.Text.Json ile serileştirme).</summary>
        private static string GovdeOlustur(string sistemTalimati, IReadOnlyList<Mesaj> gecmis)
        {
            var icerikler = gecmis.Select(m => new
            {
                role = m.Rol == MesajRolu.Kullanici ? "user" : "model",
                parts = new[] { new { text = m.Metin } }
            }).ToList();

            object govde;
            if (string.IsNullOrWhiteSpace(sistemTalimati))
            {
                govde = new { contents = icerikler };
            }
            else
            {
                govde = new
                {
                    systemInstruction = new { parts = new[] { new { text = sistemTalimati } } },
                    contents = icerikler
                };
            }

            return JsonSerializer.Serialize(govde);
        }

        private static void HttpHatasiniCevir(HttpStatusCode kod, string json)
        {
            int sayi = (int)kod;
            string ayrinti = HataMesajiniBul(json);

            if (sayi == 500 || sayi == 502 || sayi == 503 || sayi == 504)
            {
                throw new GeciciHata(sayi);
            }
            if (sayi == 429)
            {
                throw new ChatHatasi("Gemini kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.");
            }
            if (sayi == 401 || sayi == 403 || (sayi == 400 && ayrinti.Contains("API key", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ChatHatasi("Gemini API anahtarı geçersiz. Ayarlar penceresinden anahtarınızı kontrol edin.");
            }
            if (sayi == 404)
            {
                throw new ChatHatasi("Seçilen model bulunamadı. Ayarlar penceresinden geçerli bir model adı girin.");
            }

            throw new ChatHatasi("Gemini hata döndürdü (HTTP " + sayi + ")" + (ayrinti.Length > 0 ? ": " + ayrinti : "."));
        }

        private static string HataMesajiniBul(string json)
        {
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    if (belge.RootElement.TryGetProperty("error", out JsonElement hata)
                        && hata.TryGetProperty("message", out JsonElement mesaj))
                    {
                        return mesaj.GetString() ?? string.Empty;
                    }
                }
            }
            catch (JsonException)
            {
            }
            return string.Empty;
        }

        /// <summary>candidates[0].content.parts[*].text alanlarını birleştirir.</summary>
        private static string YanitiCozumle(string json)
        {
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    JsonElement kok = belge.RootElement;

                    if (kok.TryGetProperty("promptFeedback", out JsonElement geriBildirim)
                        && geriBildirim.TryGetProperty("blockReason", out _))
                    {
                        throw new ChatHatasi("Mesaj, modelin güvenlik filtresine takıldı. Farklı bir şekilde sormayı deneyin.");
                    }

                    if (!kok.TryGetProperty("candidates", out JsonElement adaylar) || adaylar.GetArrayLength() == 0)
                    {
                        throw new ChatHatasi("Model boş bir yanıt döndürdü. Tekrar deneyin.");
                    }

                    JsonElement aday = adaylar[0];
                    var metin = new StringBuilder();
                    if (aday.TryGetProperty("content", out JsonElement icerik)
                        && icerik.TryGetProperty("parts", out JsonElement parcalar))
                    {
                        foreach (JsonElement parca in parcalar.EnumerateArray())
                        {
                            if (parca.TryGetProperty("text", out JsonElement yazi))
                            {
                                metin.Append(yazi.GetString());
                            }
                        }
                    }

                    if (metin.Length == 0)
                    {
                        throw new ChatHatasi("Model boş bir yanıt döndürdü. Tekrar deneyin.");
                    }
                    return metin.ToString().Trim();
                }
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Gemini'den beklenmeyen bir cevap geldi.", ex);
            }
        }

        /// <summary>Yeniden denenebilecek geçici sunucu hatası (yalnızca bu sınıfın içinde kullanılır).</summary>
        private sealed class GeciciHata : Exception
        {
            public GeciciHata(int kod)
                : base("HTTP " + kod)
            {
                Kod = kod;
            }

            public int Kod { get; }
        }
    }
}
