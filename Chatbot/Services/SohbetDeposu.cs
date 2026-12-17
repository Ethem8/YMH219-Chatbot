using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet geçmişini dosyaya kaydeder ve dosyadan okur.
    /// .json: tekrar açılıp sohbete devam edilebilir. .txt: yalnızca okumak için dışa aktarım.
    /// </summary>
    public static class SohbetDeposu
    {
        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions { WriteIndented = true };

        public static void Kaydet(string dosyaYolu, IEnumerable<Mesaj> gecmis, string rolAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
            }

            List<Mesaj> mesajlar = gecmis.ToList();
            if (mesajlar.Count == 0)
            {
                throw new ChatHatasi("Kaydedilecek mesaj yok.");
            }

            try
            {
                if (Path.GetExtension(dosyaYolu).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    var metin = new StringBuilder();
                    metin.AppendLine("YMH219 Chatbot sohbeti · Rol: " + rolAdi + " · " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    metin.AppendLine();
                    foreach (Mesaj mesaj in mesajlar)
                    {
                        metin.AppendLine(mesaj.ToString());
                        metin.AppendLine();
                    }
                    File.WriteAllText(dosyaYolu, metin.ToString(), Encoding.UTF8);
                    return;
                }

                var kayit = new SohbetKaydi
                {
                    Rol = rolAdi,
                    KayitZamani = DateTime.Now,
                    Mesajlar = mesajlar.Select(m => new MesajKaydi { Rol = m.Rol, Metin = m.Metin, Zaman = m.Zaman }).ToList()
                };
                File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(kayit, JsonSecenekleri), Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatHatasi("Sohbet kaydedilemedi: " + ex.Message, ex);
            }
        }

        /// <summary>.json sohbet dosyasını okur. Bozuk veya başka bir dosyaysa ChatHatasi fırlatır.</summary>
        public static SohbetKaydi Yukle(string dosyaYolu)
        {
            try
            {
                SohbetKaydi kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(dosyaYolu, Encoding.UTF8));
                if (kayit == null || kayit.Mesajlar == null || kayit.Mesajlar.Count == 0
                    || kayit.Mesajlar.Any(m => string.IsNullOrWhiteSpace(m.Metin)))
                {
                    throw new ChatHatasi("Dosyada geçerli bir sohbet bulunamadı.");
                }
                return kayit;
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Dosya bir sohbet kaydı değil veya bozuk.", ex);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatHatasi("Dosya okunamadı: " + ex.Message, ex);
            }
        }
    }

    /// <summary>Dosyaya yazılan sohbet (JSON'a çevrilebilmesi için basit, değiştirilebilir sınıf).</summary>
    public class SohbetKaydi
    {
        public string Rol { get; set; }
        public DateTime KayitZamani { get; set; }
        public List<MesajKaydi> Mesajlar { get; set; } = new List<MesajKaydi>();

        public IEnumerable<Mesaj> MesajlariOlustur()
        {
            return Mesajlar.Select(m => new Mesaj(m.Rol, m.Metin, m.Zaman));
        }
    }

    public class MesajKaydi
    {
        public MesajRolu Rol { get; set; }
        public string Metin { get; set; }
        public DateTime Zaman { get; set; }
    }
}
