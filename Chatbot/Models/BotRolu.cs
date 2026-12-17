using System.Collections.Generic;

namespace Chatbot.Models
{
    /// <summary>
    /// Botun üstleneceği rol: modele "sistem talimatı" olarak gönderilir ve botun nasıl
    /// davranacağını belirler (ör. ders asistanı gibi cevap vermesi).
    /// </summary>
    public class BotRolu
    {
        public BotRolu(string ad, string talimat)
        {
            Ad = ad;
            Talimat = talimat ?? string.Empty;
        }

        public string Ad { get; }
        public string Talimat { get; }

        /// <summary>Hazır roller. İlki varsayılandır (talimatsız, genel sohbet).</summary>
        public static IReadOnlyList<BotRolu> HazirRoller { get; } = new List<BotRolu>
        {
            new BotRolu("Genel asistan", string.Empty),
            new BotRolu("C# ders asistanı",
                "Sen üniversite 2. sınıf Nesne Tabanlı Programlama (C#) dersinin asistanısın. " +
                "Soruları Türkçe, adım adım ve kısa kod örnekleriyle açıkla. Ödevin tamamını yazmak yerine " +
                "öğrencinin kendi çözümüne ulaşmasına yardımcı ol."),
            new BotRolu("İngilizce öğretmeni",
                "Sen sabırlı bir İngilizce öğretmenisin. Kullanıcı İngilizce yazarsa hatalarını nazikçe düzelt ve " +
                "kısa bir açıklama ekle; Türkçe yazarsa İngilizcesini öğret. Cevapların kısa olsun."),
            new BotRolu("Kısa ve öz",
                "Her soruya en fazla üç cümleyle, doğrudan ve Türkçe cevap ver.")
        };

        public override string ToString()
        {
            return Ad; // ComboBox'ta görünen ad
        }
    }
}
