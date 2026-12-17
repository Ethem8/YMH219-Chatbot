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
        private readonly ChatServisi chatServisi = new ChatServisi(new AnahtarsizSaglayici());
        private CancellationTokenSource iptalKaynagi;
        private bool yuklendi; // açılışta rol seçilirken bilgi mesajı yazılmasın

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ayarlar = Ayarlar.Yukle();
            ServisiHazirla();
            RolleriDoldur();

            BilgiYaz("Merhaba! Bir mesaj yazıp Enter'a basın. Bot konuşmanın önceki kısmını hatırlar.");
            if (!ayarlar.AnahtarVarMi)
            {
                BilgiYaz("Henüz bir Gemini API anahtarı girilmemiş. Sağ üstteki \"Ayarlar\" butonundan ekleyin.");
            }
            yuklendi = true;
            txtMesaj.Select();
        }

        /// <summary>Ayarlara göre sağlayıcıyı seçer (çok biçimlilik). Geçmiş korunur, yalnızca model değişir.</summary>
        private void ServisiHazirla()
        {
            chatServisi.Saglayici = ayarlar.AnahtarVarMi
                ? new GeminiSaglayici(ayarlar.ApiAnahtari, ayarlar.Model)
                : new AnahtarsizSaglayici();
            lblModel.Text = "Model: " + chatServisi.Saglayici.Ad;
        }

        private void RolleriDoldur()
        {
            cmbRol.Items.Clear();
            foreach (BotRolu rol in BotRolu.HazirRoller)
            {
                cmbRol.Items.Add(rol);
            }
            cmbRol.SelectedIndex = 0;
        }

        private BotRolu SeciliRol
        {
            get { return cmbRol.SelectedItem as BotRolu ?? BotRolu.HazirRoller[0]; }
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            chatServisi.SistemTalimati = SeciliRol.Talimat;
            if (yuklendi)
            {
                BilgiYaz("Bot rolü: " + SeciliRol.Ad + ". Sonraki mesajlardan itibaren bu role göre cevap verecek.");
            }
            txtMesaj.Select();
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
            if (metin.Trim().Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                YeniSohbet(onayIste: false);
                return;
            }

            try
            {
                ChatServisi.MesajiDogrula(metin);
            }
            catch (ChatHatasi ex)
            {
                DurumYaz(ex.Message, true);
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

        private void btnYeniSohbet_Click(object sender, EventArgs e)
        {
            YeniSohbet(onayIste: true);
        }

        /// <summary>Konuşma geçmişini siler; bot önceki mesajları artık hatırlamaz.</summary>
        private void YeniSohbet(bool onayIste)
        {
            if (chatServisi.Gecmis.Count > 0 && onayIste)
            {
                DialogResult cevap = MessageBox.Show(this,
                    "Bu sohbetteki " + chatServisi.Gecmis.Count + " mesaj silinecek ve bot önceki konuşmayı unutacak. Devam edilsin mi?",
                    "Yeni sohbet", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
            }

            chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            BilgiYaz("Yeni sohbet başladı. Geçmiş temizlendi.");
            DurumYaz("Geçmiş temizlendi", false);
            txtMesaj.Select();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (chatServisi.Gecmis.Count == 0)
            {
                DurumYaz("Kaydedilecek mesaj yok.", true);
                return;
            }

            using (var pencere = new SaveFileDialog())
            {
                pencere.Title = "Sohbeti kaydet";
                pencere.Filter = "Sohbet dosyası (*.json)|*.json|Metin dosyası (*.txt)|*.txt";
                pencere.FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    SohbetDeposu.Kaydet(pencere.FileName, chatServisi.Gecmis, SeciliRol.Ad);
                    DurumYaz("Sohbet kaydedildi: " + pencere.FileName, false);
                }
                catch (ChatHatasi ex)
                {
                    HataYaz(ex.Message);
                }
            }
        }

        private void btnAc_Click(object sender, EventArgs e)
        {
            using (var pencere = new OpenFileDialog())
            {
                pencere.Title = "Kayıtlı sohbeti aç";
                pencere.Filter = "Sohbet dosyası (*.json)|*.json";
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    SohbetKaydi kayit = SohbetDeposu.Yukle(pencere.FileName);
                    chatServisi.GecmisiYukle(kayit.MesajlariOlustur());

                    // Kayıttaki rol hazır rollerden biriyse onu da seç.
                    for (int i = 0; i < cmbRol.Items.Count; i++)
                    {
                        if (cmbRol.Items[i] is BotRolu rol && rol.Ad == kayit.Rol)
                        {
                            yuklendi = false;
                            cmbRol.SelectedIndex = i;
                            yuklendi = true;
                        }
                    }

                    rtbSohbet.Clear();
                    BilgiYaz("Kayıtlı sohbet açıldı (" + kayit.KayitZamani.ToString("dd.MM.yyyy HH:mm") + "). Kaldığınız yerden devam edebilirsiniz.");
                    foreach (Mesaj mesaj in chatServisi.Gecmis)
                    {
                        MesajYaz(mesaj);
                    }
                    DurumYaz(chatServisi.Gecmis.Count + " mesaj yüklendi", false);
                }
                catch (ChatHatasi ex)
                {
                    HataYaz(ex.Message);
                }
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
            BilgiYaz("Ayarlar kaydedildi. Kullanılan model: " + chatServisi.Saglayici.Ad);
        }

        private void BeklemeModu(bool bekleniyor)
        {
            btnGonder.Enabled = !bekleniyor;
            btnIptal.Enabled = bekleniyor;
            btnAyarlar.Enabled = !bekleniyor;
            cmbRol.Enabled = !bekleniyor;
            btnYeniSohbet.Enabled = !bekleniyor;
            btnAc.Enabled = !bekleniyor;
            btnKaydet.Enabled = !bekleniyor;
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
