namespace Chatbot
{
    partial class AyarlarForm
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
            lblAnahtar = new System.Windows.Forms.Label();
            txtAnahtar = new System.Windows.Forms.TextBox();
            chkGoster = new System.Windows.Forms.CheckBox();
            lnkAnahtarAl = new System.Windows.Forms.LinkLabel();
            lblAnahtarNotu = new System.Windows.Forms.Label();
            lblModel = new System.Windows.Forms.Label();
            cmbModel = new System.Windows.Forms.ComboBox();
            lblDosya = new System.Windows.Forms.Label();
            btnKaydet = new System.Windows.Forms.Button();
            btnVazgec = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblAnahtar
            //
            lblAnahtar.AutoSize = true;
            lblAnahtar.Location = new System.Drawing.Point(16, 18);
            lblAnahtar.Name = "lblAnahtar";
            lblAnahtar.Text = "Gemini API anahtarı";
            //
            // txtAnahtar
            //
            txtAnahtar.Location = new System.Drawing.Point(16, 38);
            txtAnahtar.Name = "txtAnahtar";
            txtAnahtar.Size = new System.Drawing.Size(408, 23);
            txtAnahtar.TabIndex = 0;
            txtAnahtar.UseSystemPasswordChar = true;
            //
            // chkGoster
            //
            chkGoster.AutoSize = true;
            chkGoster.Location = new System.Drawing.Point(16, 67);
            chkGoster.Name = "chkGoster";
            chkGoster.TabIndex = 1;
            chkGoster.Text = "Anahtarı göster";
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;
            //
            // lnkAnahtarAl
            //
            lnkAnahtarAl.AutoSize = true;
            lnkAnahtarAl.Location = new System.Drawing.Point(300, 68);
            lnkAnahtarAl.Name = "lnkAnahtarAl";
            lnkAnahtarAl.TabIndex = 2;
            lnkAnahtarAl.TabStop = true;
            lnkAnahtarAl.Text = "Anahtar nasıl alınır?";
            lnkAnahtarAl.LinkClicked += lnkAnahtarAl_LinkClicked;
            //
            // lblAnahtarNotu
            //
            lblAnahtarNotu.ForeColor = System.Drawing.Color.DimGray;
            lblAnahtarNotu.Location = new System.Drawing.Point(16, 92);
            lblAnahtarNotu.Name = "lblAnahtarNotu";
            lblAnahtarNotu.Size = new System.Drawing.Size(408, 18);
            lblAnahtarNotu.Text = "Anahtar yalnızca bu bilgisayarda saklanır, repoya yüklenmez.";
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new System.Drawing.Point(16, 122);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model";
            //
            // cmbModel
            //
            cmbModel.Items.AddRange(new object[] { "gemini-3.5-flash-lite", "gemini-3.5-flash", "gemini-flash-latest" });
            cmbModel.Location = new System.Drawing.Point(16, 142);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new System.Drawing.Size(408, 23);
            cmbModel.TabIndex = 3;
            //
            // lblDosya
            //
            lblDosya.ForeColor = System.Drawing.Color.DimGray;
            lblDosya.Location = new System.Drawing.Point(16, 176);
            lblDosya.Name = "lblDosya";
            lblDosya.Size = new System.Drawing.Size(408, 34);
            //
            // btnKaydet
            //
            btnKaydet.Location = new System.Drawing.Point(232, 222);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(92, 30);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(332, 222);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(92, 30);
            btnVazgec.TabIndex = 5;
            btnVazgec.Text = "Vazgeç";
            btnVazgec.UseVisualStyleBackColor = true;
            //
            // AyarlarForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(440, 268);
            Controls.Add(lblAnahtar);
            Controls.Add(txtAnahtar);
            Controls.Add(chkGoster);
            Controls.Add(lnkAnahtarAl);
            Controls.Add(lblAnahtarNotu);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(lblDosya);
            Controls.Add(btnKaydet);
            Controls.Add(btnVazgec);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AyarlarForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ayarlar";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblAnahtar;
        private System.Windows.Forms.TextBox txtAnahtar;
        private System.Windows.Forms.CheckBox chkGoster;
        private System.Windows.Forms.LinkLabel lnkAnahtarAl;
        private System.Windows.Forms.Label lblAnahtarNotu;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Label lblDosya;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnVazgec;
    }
}
