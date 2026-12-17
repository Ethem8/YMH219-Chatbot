using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet mantığı: konuşma geçmişini tutar, her yeni mesajda geçmişi modele gönderir ve yanıtı geçmişe ekler.
    /// Hangi modelin kullanıldığını bilmez; <see cref="ILlmSaglayici"/> arayüzüyle çalışır.
    /// </summary>
    public class ChatServisi
    {
        /// <summary>Modele gönderilecek en fazla mesaj sayısı (çok uzun sohbetlerde istek büyümesin diye).</summary>
        public const int BaglamSiniri = 40;

        public const int AzamiMesajUzunlugu = 4000;

        private readonly List<Mesaj> gecmis = new List<Mesaj>();
        private ILlmSaglayici saglayici;

        public ChatServisi(ILlmSaglayici saglayici)
        {
            Saglayici = saglayici;
        }

        /// <summary>Konuşma geçmişi (dışarıdan yalnızca okunabilir; değiştirmek için servis metotları kullanılır).</summary>
        public IReadOnlyList<Mesaj> Gecmis
        {
            get { return gecmis.AsReadOnly(); }
        }

        public ILlmSaglayici Saglayici
        {
            get { return saglayici; }
            set { saglayici = value ?? throw new ArgumentNullException(nameof(value)); }
        }

        /// <summary>Botun rolü/davranışı (ör. "Sen bir ders asistanısın"). Boş olabilir.</summary>
        public string SistemTalimati { get; set; } = string.Empty;

        public bool MesgulMu { get; private set; }

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, modelden yanıt alır ve yanıtı da geçmişe ekler.
        /// İstek başarısız olursa kullanıcı mesajı geçmişten geri alınır; böylece geçmiş tutarlı kalır
        /// ve kullanıcı aynı mesajı yeniden gönderebilir.
        /// </summary>
        public async Task<Mesaj> GonderAsync(string metin, CancellationToken iptal)
        {
            MesajiDogrula(metin);
            if (MesgulMu)
            {
                throw new ChatHatasi("Önceki mesajın yanıtı bekleniyor.");
            }

            var kullaniciMesaji = new Mesaj(MesajRolu.Kullanici, metin);
            gecmis.Add(kullaniciMesaji);
            MesgulMu = true;
            try
            {
                string yanit = await saglayici.YanitAlAsync(SistemTalimati, ModeleGidecekGecmis(), iptal);
                var botMesaji = new Mesaj(MesajRolu.Bot, yanit);
                gecmis.Add(botMesaji);
                return botMesaji;
            }
            catch
            {
                gecmis.Remove(kullaniciMesaji);
                throw;
            }
            finally
            {
                MesgulMu = false;
            }
        }

        public void GecmisiTemizle()
        {
            if (MesgulMu)
            {
                throw new ChatHatasi("Yanıt beklenirken geçmiş temizlenemez.");
            }
            gecmis.Clear();
        }

        /// <summary>Kayıtlı bir sohbeti geri yükler; mevcut geçmişin yerini alır ve sohbet kaldığı yerden sürer.</summary>
        public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
        {
            if (mesajlar == null)
            {
                throw new ArgumentNullException(nameof(mesajlar));
            }
            if (MesgulMu)
            {
                throw new ChatHatasi("Yanıt beklenirken sohbet yüklenemez.");
            }
            gecmis.Clear();
            gecmis.AddRange(mesajlar.OrderBy(m => m.Zaman));
        }

        public static void MesajiDogrula(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ChatHatasi("Boş mesaj gönderilemez.");
            }
            if (metin.Trim().Length > AzamiMesajUzunlugu)
            {
                throw new ChatHatasi("Mesaj en fazla " + AzamiMesajUzunlugu + " karakter olabilir.");
            }
        }

        /// <summary>Son <see cref="BaglamSiniri"/> mesaj; ilk mesaj her zaman kullanıcının olmalı (Gemini kuralı).</summary>
        private IReadOnlyList<Mesaj> ModeleGidecekGecmis()
        {
            List<Mesaj> son = gecmis.Skip(Math.Max(0, gecmis.Count - BaglamSiniri)).ToList();
            while (son.Count > 0 && son[0].Rol != MesajRolu.Kullanici)
            {
                son.RemoveAt(0);
            }
            return son;
        }
    }
}
