using System;

namespace Chatbot.Models
{
    /// <summary>Mesajı kimin yazdığı.</summary>
    public enum MesajRolu
    {
        Kullanici,
        Bot
    }

    /// <summary>Sohbetteki tek bir mesaj. Oluşturulduktan sonra değiştirilemez.</summary>
    public class Mesaj
    {
        public Mesaj(MesajRolu rol, string metin)
            : this(rol, metin, DateTime.Now)
        {
        }

        public Mesaj(MesajRolu rol, string metin, DateTime zaman)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new ArgumentException("Mesaj metni boş olamaz.", nameof(metin));
            }

            Rol = rol;
            Metin = metin.Trim();
            Zaman = zaman;
        }

        public MesajRolu Rol { get; }
        public string Metin { get; }
        public DateTime Zaman { get; }

        public override string ToString()
        {
            string kim = Rol == MesajRolu.Kullanici ? "Sen" : "Bot";
            return "[" + Zaman.ToString("HH:mm") + "] " + kim + ": " + Metin;
        }
    }
}
