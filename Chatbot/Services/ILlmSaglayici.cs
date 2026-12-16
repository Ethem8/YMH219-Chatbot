using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Bir dil modeli servisi (Gemini, Ollama...). ChatServisi modelle yalnızca bu arayüz
    /// üzerinden konuşur; bu sayede servis değiştirilince sohbet mantığı değişmez (çok biçimlilik).
    /// </summary>
    public interface ILlmSaglayici
    {
        /// <summary>Arayüzde gösterilecek ad (ör. "Gemini · gemini-3.5-flash-lite").</summary>
        string Ad { get; }

        /// <summary>
        /// Konuşma geçmişinin tamamını (son mesaj kullanıcınınki) modele gönderir ve botun yanıtını döndürür.
        /// Hata durumunda <see cref="ChatHatasi"/> fırlatır.
        /// </summary>
        Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<Mesaj> gecmis, CancellationToken iptal);
    }
}
