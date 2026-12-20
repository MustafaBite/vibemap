namespace VibeMap.Forms
{
    partial class FrmApiSettings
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
            this.pnlCard = new DevExpress.XtraEditors.PanelControl();
            this.lblHeader = new DevExpress.XtraEditors.LabelControl();
            this.lblNote = new DevExpress.XtraEditors.LabelControl();
            this.lblGemini = new DevExpress.XtraEditors.LabelControl();
            this.txtGeminiKey = new DevExpress.XtraEditors.TextEdit();
            this.lblOpenAi = new DevExpress.XtraEditors.LabelControl();
            this.txtOpenAiKey = new DevExpress.XtraEditors.TextEdit();
            this.lblSpotifyId = new DevExpress.XtraEditors.LabelControl();
            this.txtSpotifyClientId = new DevExpress.XtraEditors.TextEdit();
            this.lblSpotifySecret = new DevExpress.XtraEditors.LabelControl();
            this.txtSpotifyClientSecret = new DevExpress.XtraEditors.TextEdit();
            this.lblTmdb = new DevExpress.XtraEditors.LabelControl();
            this.txtTmdbKey = new DevExpress.XtraEditors.TextEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCard)).BeginInit();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGeminiKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOpenAiKey.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpotifyClientId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpotifyClientSecret.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTmdbKey.Properties)).BeginInit();
            this.SuspendLayout();

            this.pnlCard.Location = new System.Drawing.Point(25, 20);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(510, 470);
            this.pnlCard.Controls.Add(this.lblHeader);
            this.pnlCard.Controls.Add(this.lblNote);
            this.pnlCard.Controls.Add(this.lblGemini);
            this.pnlCard.Controls.Add(this.txtGeminiKey);
            this.pnlCard.Controls.Add(this.lblOpenAi);
            this.pnlCard.Controls.Add(this.txtOpenAiKey);
            this.pnlCard.Controls.Add(this.lblSpotifyId);
            this.pnlCard.Controls.Add(this.txtSpotifyClientId);
            this.pnlCard.Controls.Add(this.lblSpotifySecret);
            this.pnlCard.Controls.Add(this.txtSpotifyClientSecret);
            this.pnlCard.Controls.Add(this.lblTmdb);
            this.pnlCard.Controls.Add(this.txtTmdbKey);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.btnCancel);

            this.lblHeader.Location = new System.Drawing.Point(24, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(460, 28);
            this.lblHeader.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblHeader.Text = "API & Platform Entegrasyon Ayarları";

            this.lblNote.Location = new System.Drawing.Point(24, 48);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(460, 38);
            this.lblNote.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblNote.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblNote.Appearance.Options.UseTextOptions = true;
            this.lblNote.Text = "Steam anahtar gerektirmez. Diğer anahtarlar boş bırakılırsa uygulama ücretsiz fallback ve yerel katalog ile çalışır.";

            this.lblGemini.Location = new System.Drawing.Point(24, 96);
            this.lblGemini.Name = "lblGemini";
            this.lblGemini.Text = "Google Gemini API Key (AI Öneri):";
            this.txtGeminiKey.Location = new System.Drawing.Point(24, 120);
            this.txtGeminiKey.Name = "txtGeminiKey";
            this.txtGeminiKey.Size = new System.Drawing.Size(460, 28);
            this.txtGeminiKey.Properties.UseSystemPasswordChar = true;

            this.lblOpenAi.Location = new System.Drawing.Point(24, 158);
            this.lblOpenAi.Name = "lblOpenAi";
            this.lblOpenAi.Text = "OpenAI API Key (Alternatif AI Öneri):";
            this.txtOpenAiKey.Location = new System.Drawing.Point(24, 182);
            this.txtOpenAiKey.Name = "txtOpenAiKey";
            this.txtOpenAiKey.Size = new System.Drawing.Size(460, 28);
            this.txtOpenAiKey.Properties.UseSystemPasswordChar = true;

            this.lblSpotifyId.Location = new System.Drawing.Point(24, 220);
            this.lblSpotifyId.Name = "lblSpotifyId";
            this.lblSpotifyId.Text = "Spotify Client ID (Canlı Spotify Arama):";
            this.txtSpotifyClientId.Location = new System.Drawing.Point(24, 244);
            this.txtSpotifyClientId.Name = "txtSpotifyClientId";
            this.txtSpotifyClientId.Size = new System.Drawing.Size(460, 28);

            this.lblSpotifySecret.Location = new System.Drawing.Point(24, 282);
            this.lblSpotifySecret.Name = "lblSpotifySecret";
            this.lblSpotifySecret.Text = "Spotify Client Secret:";
            this.txtSpotifyClientSecret.Location = new System.Drawing.Point(24, 306);
            this.txtSpotifyClientSecret.Name = "txtSpotifyClientSecret";
            this.txtSpotifyClientSecret.Size = new System.Drawing.Size(460, 28);
            this.txtSpotifyClientSecret.Properties.UseSystemPasswordChar = true;

            this.lblTmdb.Location = new System.Drawing.Point(24, 344);
            this.lblTmdb.Name = "lblTmdb";
            this.lblTmdb.Text = "TMDB API Key (Netflix TR Film/Dizi Kataloğu):";
            this.txtTmdbKey.Location = new System.Drawing.Point(24, 368);
            this.txtTmdbKey.Name = "txtTmdbKey";
            this.txtTmdbKey.Size = new System.Drawing.Size(460, 28);
            this.txtTmdbKey.Properties.UseSystemPasswordChar = true;

            this.btnSave.Location = new System.Drawing.Point(24, 412);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(220, 40);
            this.btnSave.Text = "Kaydet";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Location = new System.Drawing.Point(264, 412);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(220, 40);
            this.btnCancel.Text = "İptal";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 510);
            this.Controls.Add(this.pnlCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmApiSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VibeMap | API Ayarları";

            ((System.ComponentModel.ISupportInitialize)(this.pnlCard)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGeminiKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOpenAiKey.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpotifyClientId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSpotifyClientSecret.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTmdbKey.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl pnlCard;
        private DevExpress.XtraEditors.LabelControl lblHeader;
        private DevExpress.XtraEditors.LabelControl lblNote;
        private DevExpress.XtraEditors.LabelControl lblGemini;
        private DevExpress.XtraEditors.TextEdit txtGeminiKey;
        private DevExpress.XtraEditors.LabelControl lblOpenAi;
        private DevExpress.XtraEditors.TextEdit txtOpenAiKey;
        private DevExpress.XtraEditors.LabelControl lblSpotifyId;
        private DevExpress.XtraEditors.TextEdit txtSpotifyClientId;
        private DevExpress.XtraEditors.LabelControl lblSpotifySecret;
        private DevExpress.XtraEditors.TextEdit txtSpotifyClientSecret;
        private DevExpress.XtraEditors.LabelControl lblTmdb;
        private DevExpress.XtraEditors.TextEdit txtTmdbKey;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
