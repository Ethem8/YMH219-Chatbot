using System;
using System.Diagnostics;
using System.Windows.Forms;
using Chatbot.Services;

namespace Chatbot
{
    /// <summary>API anahtarı ve model ayarları. Anahtar yalnızca bu bilgisayarda saklanır.</summary>
    public partial class AyarlarForm : Form
    {
        private readonly Ayarlar ayarlar;

        public AyarlarForm(Ayarlar ayarlar)
        {
            InitializeComponent();
            this.ayarlar = ayarlar ?? throw new ArgumentNullException(nameof(ayarlar));

            txtAnahtar.Text = ayarlar.ApiAnahtari;
            cmbModel.Text = ayarlar.Model;
            lblDosya.Text = "Kayıt yeri: " + Ayarlar.DosyaYolu;

            if (ayarlar.AnahtarOrtamDegiskenindenMi)
            {
                txtAnahtar.Enabled = false;
                chkGoster.Enabled = false;
                lblAnahtarNotu.Text = "Anahtar GEMINI_API_KEY ortam değişkeninden okunuyor.";
            }
        }

        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtAnahtar.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void lnkAnahtarAl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://aistudio.google.com/apikey") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Tarayıcı açılamadı: " + ex.Message, "Ayarlar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string model = cmbModel.Text.Trim();
            if (model.Length == 0 || model.Contains(' '))
            {
                MessageBox.Show(this, "Geçerli bir model adı girin (ör. " + Ayarlar.VarsayilanModel + ").", "Ayarlar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbModel.Focus();
                return;
            }

            if (!ayarlar.AnahtarOrtamDegiskenindenMi)
            {
                ayarlar.ApiAnahtari = txtAnahtar.Text.Trim();
            }
            ayarlar.Model = model;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
