using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using VibeMap.Services;
using VibeMap.Utils;

namespace VibeMap.Forms
{
    public partial class FrmRecommendation : XtraForm
    {
        private string _link;
        private string _username;
        private string _category;
        private string _title;
        private string _imagePath;

        public FrmRecommendation(Recommendation rec, string username)
            : this(
                username,
                rec.Category,
                rec.Title,
                rec.Description,
                rec.ImagePath,
                rec.ActionLink,
                rec.GetPlatformBadgeText(),
                rec.GetActionButtonText())
        {
        }

        public FrmRecommendation(
            string username,
            string category,
            string title,
            string description,
            string imagePath,
            string link,
            string sourceBadge = null,
            string actionButtonText = null)
        {
            InitializeComponent();
            ThemeManager.ApplyGlobalBackground(this);
            ThemeManager.ApplyTheme(this, ThemeManager.CurrentTheme);

            _username = username;
            _category = category;
            _title = title;
            _link = link;
            _imagePath = imagePath;

            lblTitle.Text = title;
            lblDescription.Text = description;

            var entity = Entities.ContentItem.Create(category, "", title, description, imagePath, link, sourceBadge);
            lblSourceBadge.Text = $"Kaynak: {(string.IsNullOrWhiteSpace(sourceBadge) ? entity.GetPlatformDisplayName() : sourceBadge)}";
            btnAction.Text = string.IsNullOrWhiteSpace(actionButtonText) ? entity.GetActionButtonText() : actionButtonText;

            this.Load += async (s, e) => await LoadImageAsync();
        }

        private async Task LoadImageAsync()
        {
            string fallbackAsset = null;
            if (string.Equals(_category, "MÜZİK", StringComparison.OrdinalIgnoreCase))
                fallbackAsset = @"Assets\hero_music.png";
            else if (string.Equals(_category, "OYUNLAR", StringComparison.OrdinalIgnoreCase))
                fallbackAsset = @"Assets\hero_games.png";
            else if (string.Equals(_category, "DİZİLER", StringComparison.OrdinalIgnoreCase))
                fallbackAsset = @"Assets\hero_series.png";
            else
                fallbackAsset = @"Assets\hero_movies.png";

            Image img = await ImageLoader.LoadImageAsync(_imagePath);
            if (img == null && !string.IsNullOrEmpty(fallbackAsset))
            {
                img = await ImageLoader.LoadImageAsync(fallbackAsset);
            }

            if (img != null && !this.IsDisposed && picHero.IsHandleCreated)
            {
                picHero.Image = img;
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_link))
            {
                try
                {
                    UpdateUserAction("İzlenenler");
                    Process.Start(new ProcessStartInfo(_link) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Link açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void btnTrackAction_Click(object sender, EventArgs e)
        {
            if (!(sender is SimpleButton btn)) return;

            string status = "Çöp";
            if (btn == btnWatched) status = "İzlenenler";
            if (btn == btnWishlist) status = "Daha Sonra";

            if (UpdateUserAction(status))
            {
                string msg = status == "Daha Sonra" ? "Daha Sonra listesine eklendi!" :
                             status == "İzlenenler" ? "İzledim listesine eklendi!" :
                             "Çöp'e taşındı.";

                XtraMessageBox.Show(msg, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool UpdateUserAction(string status)
        {
            try
            {
                using (var con = DbConnection.GetUserConnection())
                {
                    con.Open();
                    using (var cmd = new System.Data.SQLite.SQLiteCommand(con))
                    {
                        cmd.CommandText = "DELETE FROM UserActions WHERE Username = @u AND Title = @t";
                        cmd.Parameters.AddWithValue("@u", _username);
                        cmd.Parameters.AddWithValue("@t", _title);
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "INSERT INTO UserActions (Username, Category, Title, Status, Timestamp) VALUES (@u, @c, @t, @s, @tm)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@u", _username);
                        cmd.Parameters.AddWithValue("@c", _category);
                        cmd.Parameters.AddWithValue("@t", _title);
                        cmd.Parameters.AddWithValue("@s", status);
                        cmd.Parameters.AddWithValue("@tm", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
