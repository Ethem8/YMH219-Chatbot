namespace Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            araclar = new System.Windows.Forms.ToolStrip();
            btnAyarlar = new System.Windows.Forms.ToolStripButton();
            btnYeniSohbet = new System.Windows.Forms.ToolStripButton();
            btnAc = new System.Windows.Forms.ToolStripButton();
            btnKaydet = new System.Windows.Forms.ToolStripButton();
            ayirici1 = new System.Windows.Forms.ToolStripSeparator();
            lblRol = new System.Windows.Forms.ToolStripLabel();
            cmbRol = new System.Windows.Forms.ToolStripComboBox();
            rtbSohbet = new System.Windows.Forms.RichTextBox();
            pnlAlt = new System.Windows.Forms.Panel();
            txtMesaj = new System.Windows.Forms.TextBox();
            btnGonder = new System.Windows.Forms.Button();
            btnIptal = new System.Windows.Forms.Button();
            lblIpucu = new System.Windows.Forms.Label();
            durumCubugu = new System.Windows.Forms.StatusStrip();
            lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            prgBekleniyor = new System.Windows.Forms.ToolStripProgressBar();
            lblModel = new System.Windows.Forms.ToolStripStatusLabel();
            araclar.SuspendLayout();
            pnlAlt.SuspendLayout();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // araclar
            //
            araclar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            araclar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { btnYeniSohbet, btnAc, btnKaydet, ayirici1, lblRol, cmbRol, btnAyarlar });
            araclar.Location = new System.Drawing.Point(0, 0);
            araclar.Name = "araclar";
            araclar.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            araclar.Size = new System.Drawing.Size(900, 27);
            araclar.TabIndex = 0;
            //
            // btnYeniSohbet
            //
            btnYeniSohbet.Name = "btnYeniSohbet";
            btnYeniSohbet.Text = "＋ Yeni sohbet";
            btnYeniSohbet.ToolTipText = "Geçmişi temizler (sohbet kutusuna /temizle yazmak da aynı işi yapar)";
            btnYeniSohbet.Click += btnYeniSohbet_Click;
            //
            // btnAc
            //
            btnAc.Name = "btnAc";
            btnAc.Text = "📂 Aç";
            btnAc.ToolTipText = "Kayıtlı bir sohbeti açıp devam et";
            btnAc.Click += btnAc_Click;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.ToolTipText = "Sohbeti .json (tekrar açılabilir) veya .txt olarak kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // ayirici1
            //
            ayirici1.Name = "ayirici1";
            //
            // lblRol
            //
            lblRol.Name = "lblRol";
            lblRol.Text = "Bot rolü:";
            //
            // cmbRol
            //
            cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new System.Drawing.Size(180, 23);
            cmbRol.ToolTipText = "Botun nasıl davranacağını seçin (sistem talimatı)";
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            //
            // btnAyarlar
            //
            btnAyarlar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new System.Drawing.Size(60, 20);
            btnAyarlar.Text = "⚙ Ayarlar";
            btnAyarlar.Click += btnAyarlar_Click;
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = System.Drawing.Color.White;
            rtbSohbet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            rtbSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            rtbSohbet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            rtbSohbet.Location = new System.Drawing.Point(0, 27);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new System.Drawing.Size(900, 469);
            rtbSohbet.TabIndex = 1;
            rtbSohbet.TabStop = false;
            rtbSohbet.Text = "";
            //
            // pnlAlt
            //
            pnlAlt.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            pnlAlt.Controls.Add(lblIpucu);
            pnlAlt.Controls.Add(btnIptal);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(0, 496);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new System.Windows.Forms.Padding(12);
            pnlAlt.Size = new System.Drawing.Size(900, 122);
            pnlAlt.TabIndex = 2;
            //
            // txtMesaj
            //
            txtMesaj.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMesaj.Location = new System.Drawing.Point(12, 12);
            txtMesaj.MaxLength = 4000;
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı yazın...";
            txtMesaj.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtMesaj.Size = new System.Drawing.Size(746, 76);
            txtMesaj.TabIndex = 0;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnGonder.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGonder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnGonder.ForeColor = System.Drawing.Color.White;
            btnGonder.Location = new System.Drawing.Point(770, 12);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new System.Drawing.Size(118, 36);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnIptal.Enabled = false;
            btnIptal.Location = new System.Drawing.Point(770, 54);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(118, 34);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            //
            // lblIpucu
            //
            lblIpucu.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblIpucu.AutoSize = true;
            lblIpucu.ForeColor = System.Drawing.Color.DimGray;
            lblIpucu.Location = new System.Drawing.Point(12, 94);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new System.Drawing.Size(340, 15);
            lblIpucu.TabIndex = 3;
            lblIpucu.Text = "Enter: gönder · Shift+Enter: yeni satır · /temizle: geçmişi sil";
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblDurum, prgBekleniyor, lblModel });
            durumCubugu.Location = new System.Drawing.Point(0, 618);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Size = new System.Drawing.Size(900, 22);
            durumCubugu.TabIndex = 3;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new System.Drawing.Size(600, 17);
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // prgBekleniyor
            //
            prgBekleniyor.MarqueeAnimationSpeed = 30;
            prgBekleniyor.Name = "prgBekleniyor";
            prgBekleniyor.Size = new System.Drawing.Size(100, 16);
            prgBekleniyor.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            prgBekleniyor.Visible = false;
            //
            // lblModel
            //
            lblModel.ForeColor = System.Drawing.Color.DimGray;
            lblModel.Name = "lblModel";
            lblModel.Size = new System.Drawing.Size(150, 17);
            //
            // MainForm
            //
            AcceptButton = null;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 640);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(araclar);
            Controls.Add(durumCubugu);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(560, 420);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            Load += MainForm_Load;
            araclar.ResumeLayout(false);
            araclar.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ToolStrip araclar;
        private System.Windows.Forms.ToolStripButton btnAyarlar;
        private System.Windows.Forms.ToolStripButton btnYeniSohbet;
        private System.Windows.Forms.ToolStripSeparator ayirici1;
        private System.Windows.Forms.ToolStripButton btnAc;
        private System.Windows.Forms.ToolStripButton btnKaydet;
        private System.Windows.Forms.ToolStripLabel lblRol;
        private System.Windows.Forms.ToolStripComboBox cmbRol;
        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.StatusStrip durumCubugu;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.ToolStripProgressBar prgBekleniyor;
        private System.Windows.Forms.ToolStripStatusLabel lblModel;
    }
}
