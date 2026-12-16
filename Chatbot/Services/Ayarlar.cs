using System;
using System.IO;
using System.Text.Json;

namespace Chatbot.Services
{
    /// <summary>
    /// Uygulama ayarları. API anahtarı kaynak kodda veya repoda DEĞİL, kullanıcının bilgisayarında
    /// %LocalAppData%\YMH219-Chatbot\ayarlar.json dosyasında tutulur. GEMINI_API_KEY ortam
    /// değişkeni tanımlıysa o önceliklidir.
    /// </summary>
    public class Ayarlar
    {
        public const string VarsayilanModel = "gemini-3.5-flash-lite";

        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions { WriteIndented = true };

        public string ApiAnahtari { get; set; } = string.Empty;
        public string Model { get; set; } = VarsayilanModel;

        public static string DosyaYolu
        {
            get
            {
                string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-Chatbot");
                return Path.Combine(klasor, "ayarlar.json");
            }
        }

        /// <summary>Anahtar ortam değişkeninden mi geliyor? (Öyleyse ayarlar penceresinde değiştirilemez.)</summary>
        public bool AnahtarOrtamDegiskenindenMi { get; private set; }

        public bool AnahtarVarMi
        {
            get { return !string.IsNullOrWhiteSpace(ApiAnahtari); }
        }

        /// <summary>Ayarları okur; dosya yoksa veya bozuksa varsayılan ayarları döndürür (uygulama çökmez).</summary>
        public static Ayarlar Yukle()
        {
            Ayarlar ayarlar = new Ayarlar();
            try
            {
                if (File.Exists(DosyaYolu))
                {
                    ayarlar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(DosyaYolu)) ?? new Ayarlar();
                }
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
            {
                ayarlar = new Ayarlar();
            }

            if (string.IsNullOrWhiteSpace(ayarlar.Model))
            {
                ayarlar.Model = VarsayilanModel;
            }

            string ortamAnahtari = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(ortamAnahtari))
            {
                ayarlar.ApiAnahtari = ortamAnahtari.Trim();
                ayarlar.AnahtarOrtamDegiskenindenMi = true;
            }

            return ayarlar;
        }

        public void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu));
            var kayit = new Ayarlar
            {
                // Ortam değişkenindeki anahtar dosyaya yazılmaz.
                ApiAnahtari = AnahtarOrtamDegiskenindenMi ? string.Empty : (ApiAnahtari ?? string.Empty).Trim(),
                Model = (Model ?? VarsayilanModel).Trim()
            };
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(kayit, JsonSecenekleri));
        }
    }
}
