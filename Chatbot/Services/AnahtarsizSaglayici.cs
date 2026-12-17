using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// API anahtarı girilmemişken kullanılan sağlayıcı (Null Object deseni). Form "anahtar var mı?" diye
    /// her yerde kontrol etmek zorunda kalmaz; mesaj gönderilince anlaşılır bir hata verir.
    /// </summary>
    public class AnahtarsizSaglayici : ILlmSaglayici
    {
        public string Ad
        {
            get { return "(API anahtarı yok)"; }
        }

        public Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<Mesaj> gecmis, CancellationToken iptal)
        {
            throw new ChatHatasi("Gemini API anahtarı girilmemiş. Sağ üstteki \"Ayarlar\" butonundan anahtarınızı ekleyin.");
        }
    }
}
