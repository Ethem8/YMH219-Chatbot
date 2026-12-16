using System;

namespace Chatbot.Services
{
    /// <summary>
    /// Kullanıcıya olduğu gibi gösterilebilecek sohbet hatası (özel exception).
    /// Ağ, zaman aşımı, kota, anahtar gibi teknik hatalar servis içinde bu sınıfa çevrilir.
    /// </summary>
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj)
            : base(mesaj)
        {
        }

        public ChatHatasi(string mesaj, Exception icHata)
            : base(mesaj, icHata)
        {
        }
    }
}
