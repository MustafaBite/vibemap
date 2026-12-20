using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using VibeMap.Utils;

namespace VibeMap.Forms
{
    public partial class FrmApiSettings : XtraForm
    {
        public FrmApiSettings()
        {
            InitializeComponent();
            ThemeManager.ApplyGlobalBackground(this);
            ThemeManager.ApplyTheme(this, ThemeManager.CurrentTheme);
            LoadValues();
        }

        private void LoadValues()
        {
            txtGeminiKey.Text = ConfigManager.GeminiApiKey;
            txtOpenAiKey.Text = ConfigManager.OpenAiApiKey;
            txtSpotifyClientId.Text = ConfigManager.SpotifyClientId;
            txtSpotifyClientSecret.Text = ConfigManager.SpotifyClientSecret;
            txtTmdbKey.Text = ConfigManager.TmdbApiKey;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigManager.GeminiApiKey = txtGeminiKey.Text.Trim();
                ConfigManager.OpenAiApiKey = txtOpenAiKey.Text.Trim();
                ConfigManager.SpotifyClientId = txtSpotifyClientId.Text.Trim();
                ConfigManager.SpotifyClientSecret = txtSpotifyClientSecret.Text.Trim();
                ConfigManager.TmdbApiKey = txtTmdbKey.Text.Trim();

                XtraMessageBox.Show(
                    "API ayarları kaydedildi! Bir sonraki öneri isteğinizde aktif olacaktır.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ayarlar kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
