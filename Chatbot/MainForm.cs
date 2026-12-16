using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot
{
    /// <summary>
    /// Sohbet penceresi. Sohbet mantığı ChatServisi'nde; form yalnızca mesajları gösterir ve
    /// kullanıcının girdisini servise iletir.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color KullaniciRengi = Color.FromArgb(37, 99, 235);
        private static readonly Color BotRengi = Color.FromArgb(22, 128, 61);
        private static readonly Color HataRengi = Color.FromArgb(185, 28, 28);

        private Ayarlar ayarlar;
        private ChatServisi chatServisi; // anahtar yoksa null; ayarlardan girilince oluşturulur
        private CancellationTokenSource iptalKaynagi;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ayarlar = Ayarlar.Yukle();
            ServisiHazirla();

            BilgiYaz("Merhaba! Bir mesaj yazıp Enter'a basın. Bot konuşmanın önceki kısmını hatırlar.");
            if (chatServisi == null)
            {
                BilgiYaz("Henüz bir Gemini API anahtarı girilmemiş. Sağ üstteki \"Ayarlar\" butonundan ekleyin.");
            }
            txtMesaj.Select();
        }

        /// <summary>Ayarlara göre sağlayıcıyı oluşturur. Geçmiş korunur, yalnızca model değişir.</summary>
        private void ServisiHazirla()
        {
            if (!ayarlar.AnahtarVarMi)
            {
                chatServisi = null;
                lblModel.Text = "Model: (anahtar yok)";
                return;
            }

            var saglayici = new GeminiSaglayici(ayarlar.ApiAnahtari, ayarlar.Model);
            if (chatServisi == null)
            {
                chatServisi = new ChatServisi(saglayici);
            }
            else
            {
                chatServisi.Saglayici = saglayici;
            }
            lblModel.Text = "Model: " + saglayici.Ad;
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            await GonderAsync();
        }

        private async void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satır ekler.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await GonderAsync();
            }
        }

        private async Task GonderAsync()
        {
            if (iptalKaynagi != null)
            {
                return; // bir yanıt zaten bekleniyor
            }

            string metin = txtMesaj.Text;
            try
            {
                ChatServisi.MesajiDogrula(metin);
            }
            catch (ChatHatasi ex)
            {
                DurumYaz(ex.Message, true);
                return;
            }

            if (chatServisi == null)
            {
                HataYaz("Gemini API anahtarı girilmemiş. \"Ayarlar\" butonundan anahtarınızı ekleyin.");
                return;
            }

            MesajYaz(new Mesaj(MesajRolu.Kullanici, metin));
            txtMesaj.Clear();
            BeklemeModu(true);

            iptalKaynagi = new CancellationTokenSource();
            try
            {
                Mesaj yanit = await chatServisi.GonderAsync(metin, iptalKaynagi.Token);
                MesajYaz(yanit);
                DurumYaz("Yanıt alındı · geçmişte " + chatServisi.Gecmis.Count + " mesaj var", false);
            }
            catch (OperationCanceledException)
            {
                // Mesaj geçmişe eklenmedi; kullanıcı düzenleyip tekrar gönderebilsin.
                txtMesaj.Text = metin;
                BilgiYaz("İstek iptal edildi; mesaj geçmişe eklenmedi.");
                DurumYaz("İptal edildi", false);
            }
            catch (ChatHatasi ex)
            {
                txtMesaj.Text = metin;
                HataYaz(ex.Message);
                DurumYaz("Hata: " + ex.Message, true);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatada da uygulama kapanmasın.
                txtMesaj.Text = metin;
                HataYaz("Beklenmeyen bir hata oluştu: " + ex.Message);
                DurumYaz("Beklenmeyen hata", true);
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                BeklemeModu(false);
                txtMesaj.Select();
                txtMesaj.SelectionStart = txtMesaj.TextLength;
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            iptalKaynagi?.Cancel();
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            using (var pencere = new AyarlarForm(ayarlar))
            {
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            try
            {
                ayarlar.Kaydet();
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                HataYaz("Ayarlar kaydedilemedi: " + ex.Message);
            }

            ServisiHazirla();
            BilgiYaz(chatServisi == null ? "Ayarlar kaydedildi (anahtar yok)." : "Ayarlar kaydedildi. Kullanılan model: " + chatServisi.Saglayici.Ad);
        }

        private void BeklemeModu(bool bekleniyor)
        {
            btnGonder.Enabled = !bekleniyor;
            btnIptal.Enabled = bekleniyor;
            btnAyarlar.Enabled = !bekleniyor;
            prgBekleniyor.Visible = bekleniyor;
            if (bekleniyor)
            {
                DurumYaz("Bot yanıt yazıyor...", false);
            }
        }

        // ---- Sohbet alanına yazma yardımcıları ----

        private void MesajYaz(Mesaj mesaj)
        {
            bool kullanici = mesaj.Rol == MesajRolu.Kullanici;
            BaslikYaz((kullanici ? "Sen" : "Bot") + "  " + mesaj.Zaman.ToString("HH:mm"), kullanici ? KullaniciRengi : BotRengi);
            MetinYaz(mesaj.Metin + Environment.NewLine + Environment.NewLine, Color.FromArgb(31, 41, 55), FontStyle.Regular);
        }

        private void BilgiYaz(string metin)
        {
            MetinYaz("ℹ " + metin + Environment.NewLine + Environment.NewLine, Color.Gray, FontStyle.Italic);
        }

        private void HataYaz(string metin)
        {
            MetinYaz("⚠ " + metin + Environment.NewLine + Environment.NewLine, HataRengi, FontStyle.Bold);
        }

        private void BaslikYaz(string metin, Color renk)
        {
            MetinYaz(metin + Environment.NewLine, renk, FontStyle.Bold);
        }

        private void MetinYaz(string metin, Color renk, FontStyle stil)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, stil);
            rtbSohbet.SelectionIndent = 16;      // yazılar pencere kenarına yapışmasın
            rtbSohbet.SelectionRightIndent = 16;
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret();
        }

        private void DurumYaz(string metin, bool hata)
        {
            lblDurum.Text = metin;
            lblDurum.ForeColor = hata ? HataRengi : SystemColors.ControlText;
        }
    }
}
