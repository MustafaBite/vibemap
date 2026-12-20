using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibeMap.Services;
using VibeMap.Utils;

namespace VibeMap.Forms
{
    public partial class FrmHome : XtraForm
    {
        private string _username;
        private string selectedCategory = "FİLMLER";
        private bool _isChangingSelection = false;
        private PanelControl pnlNavMenu;

        public FrmHome(string username)
        {
            InitializeComponent();
            _username = username;
            ThemeManager.ApplyGlobalBackground(this);
            LoadUserProfile();
            SetupNavigationContainer();
            ThemeManager.ApplyTheme(this, ThemeManager.CurrentTheme);
            btnThemeToggle.Text = ThemeManager.CurrentTheme == ThemeManager.ThemeMode.Dark ? "🌙" : "☀️";
            this.Resize += FrmHome_Resize;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            FrmHome_Resize(null, null);
        }

        private void SetupNavigationContainer()
        {
            pnlNavMenu = new PanelControl();
            pnlNavMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlNavMenu.BackColor = Color.Transparent;
            pnlNavMenu.Height = pnlTopNav.Height;
            pnlNavMenu.Tag = "KeepTransparent";

            LabelControl[] navLabels = { lblNavHome, lblNavEverything, lblNavOldRecs, lblNavWatched, lblNavWishlist, lblNavSettings };

            int currentX = 0;
            int spacing = 30;

            foreach (var lbl in navLabels)
            {
                lbl.Parent = pnlNavMenu;
                lbl.Location = new Point(currentX, 35);
                currentX += lbl.Width + spacing;
            }

            pnlNavMenu.Width = currentX - spacing;
            pnlTopNav.Controls.Add(pnlNavMenu);
            btnThemeToggle.Parent = pnlTopNav;
        }

        private void FrmHome_Resize(object sender, EventArgs e)
        {
            if (pnlNavMenu != null) LayoutHelper.CenterHorizontal(pnlNavMenu);
            btnThemeToggle.Left = pnlTopNav.Width - btnThemeToggle.Width - 20;
            pnlSettings.Left = Math.Max(10, this.ClientSize.Width - pnlSettings.Width - 20);
            LayoutHelper.CenterHorizontal(pnlCategories, 100);
            LayoutHelper.CenterHorizontal(picHeroMain, pnlCategories.Bottom + 8);
            LayoutHelper.CenterHorizontal(btnMainSelect, picHeroMain.Bottom + 5);

            picRobot.Left = this.ClientSize.Width - picRobot.Width - 60;
            picRobot.Top = this.ClientSize.Height - picRobot.Height - 90;

            if (pnlMagnified.Visible) LayoutHelper.CenterControl(pnlMagnified);
        }

        private void LoadUserProfile()
        {
            SetDefaultProfilePicture();
            lblUsername.Text = _username;

            try
            {
                using (var con = DbConnection.GetUserConnection())
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand("SELECT ProfilePicturePath, DisplayName FROM Users WHERE Username = @u", con))
                    {
                        cmd.Parameters.AddWithValue("@u", _username);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string path = reader["ProfilePicturePath"]?.ToString();
                                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                                {
                                    try { picProfile.Image = ImageLoader.LoadLocalCopy(path); } catch { }
                                }

                                string displayName = reader["DisplayName"]?.ToString();
                                if (!string.IsNullOrEmpty(displayName))
                                {
                                    lblUsername.Text = displayName;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not load full profile: " + ex.Message);
            }
        }

        private void SetDefaultProfilePicture()
        {
            string assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

            string avatarPath = Path.Combine(assetsDir, "default_avatar.png");
            if (File.Exists(avatarPath))
            {
                picProfile.Image = ImageLoader.LoadLocalCopy(avatarPath);
            }

            string robotPath = Path.Combine(assetsDir, "robot.png");
            if (File.Exists(robotPath))
            {
                try
                {
                    var loaded = ImageLoader.LoadLocalCopy(robotPath);
                    if (loaded != null)
                    {
                        Bitmap bmp = new Bitmap(loaded);
                        loaded.Dispose();
                        bmp.MakeTransparent(Color.White);
                        picRobot.Image = bmp;
                    }
                }
                catch { }
            }
            picRobot.BackColor = Color.Transparent;

            SyncCategoryUI();
        }

        private int _robotOffset = 0;
        private int _robotStep = 1;

        private void tmrRobot_Tick(object sender, EventArgs e)
        {
            _robotOffset += _robotStep;
            if (Math.Abs(_robotOffset) > 10) _robotStep *= -1;
            picRobot.Top += _robotStep;
        }

        private void CategoryCheck_Changed(object sender, EventArgs e)
        {
            if (_isChangingSelection) return;
            SyncCategoryUI();
        }

        private void SyncCategoryUI()
        {
            _isChangingSelection = true;
            try
            {
                if (chkGames.Checked) selectedCategory = "OYUNLAR";
                else if (chkSeries.Checked) selectedCategory = "DİZİLER";
                else if (chkMusic.Checked) selectedCategory = "MÜZİK";
                else if (chkMovies.Checked) selectedCategory = "FİLMLER";

                string assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
                string fileName = "hero_movies.png";

                if (selectedCategory == "OYUNLAR") fileName = "hero_games.png";
                else if (selectedCategory == "DİZİLER") fileName = "hero_series.png";
                else if (selectedCategory == "MÜZİK") fileName = "hero_music.png";

                string fullPath = Path.Combine(assetsDir, fileName);
                if (File.Exists(fullPath))
                {
                    var oldImg = picHeroMain.Image;
                    picHeroMain.Image = ImageLoader.LoadLocalCopy(fullPath);
                    if (oldImg != null) oldImg.Dispose();
                }

                btnSelectGames.Visible = (selectedCategory == "OYUNLAR");
                btnSelectSeries.Visible = (selectedCategory == "DİZİLER");
                btnSelectMovies.Visible = (selectedCategory == "FİLMLER");
                btnSelectMusic.Visible = (selectedCategory == "MÜZİK");
            }
            finally
            {
                _isChangingSelection = false;
            }
        }

        private void ApplyCosmicBackground() { }

        private void FrmHome_Load(object sender, EventArgs e)
        {
        }

        private async void GenreButton_Click(object sender, EventArgs e)
        {
            string mood;
            using (FrmMood frmMood = new FrmMood(selectedCategory))
            {
                if (frmMood.ShowDialog() != DialogResult.OK)
                    return;
                mood = frmMood.UserMood;
            }

            var sessionExcluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (true)
            {
                SetLoadingState(true);
                Recommendation rec = null;
                try
                {
                    rec = await RecommendationService.GetSmartRecommendationAsync(_username, selectedCategory, mood, sessionExcluded);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Öneri alınırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetLoadingState(false);
                }

                if (rec == null)
                {
                    XtraMessageBox.Show(
                        "Bu kategori ve ruh hali için başka yeni öneri kalmadı.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    break;
                }

                sessionExcluded.Add(rec.Title);

                using (var frmRec = new FrmRecommendation(rec, _username))
                {
                    var result = frmRec.ShowDialog();
                    if (result != DialogResult.Retry)
                        break;
                }
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            this.Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
            pnlCategories.Enabled = !isLoading;
            btnMainSelect.Enabled = !isLoading;
        }

        private void lblNavSettings_Click(object sender, EventArgs e)
        {
            pnlSettings.Visible = !pnlSettings.Visible;
            if (pnlSettings.Visible)
            {
                pnlSettings.BringToFront();
            }
        }

        private void lblNavEverything_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCatalog(_username))
            {
                frm.ShowDialog();
            }
        }

        private void lblNavList_Click(object sender, EventArgs e)
        {
            if (!(sender is LabelControl lbl)) return;

            string filter = "Daha Sonra";
            string title = "Daha Sonra";

            if (lbl == lblNavWatched)
            {
                filter = "İzlenenler";
                title = "İzledim";
            }
            else if (lbl == lblNavOldRecs)
            {
                filter = "Çöp";
                title = "Çöp";
            }

            using (var frm = new FrmContentList(_username, filter, title))
            {
                frm.ShowDialog();
            }
        }

        private void lblChangePicture_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Select Profile Picture";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string uploadsDir = Path.Combine(Application.StartupPath, "Uploads");
                        if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);

                        string ext = Path.GetExtension(ofd.FileName);
                        string newFileName = $"profile_{_username}_{DateTime.Now.Ticks}{ext}";
                        string destPath = Path.Combine(uploadsDir, newFileName);

                        File.Copy(ofd.FileName, destPath, true);

                        using (var con = DbConnection.GetUserConnection())
                        {
                            con.Open();
                            using (var cmd = new SQLiteCommand("UPDATE Users SET ProfilePicturePath = @p WHERE Username = @u", con))
                            {
                                cmd.Parameters.AddWithValue("@p", destPath);
                                cmd.Parameters.AddWithValue("@u", _username);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        picProfile.Image = ImageLoader.LoadLocalCopy(destPath);
                        XtraMessageBox.Show("Profil fotoğrafı güncellendi ve kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        pnlSettings.Visible = false;
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void lblChangeName_Click(object sender, EventArgs e)
        {
            string newName = XtraInputBox.Show("Yeni isminizi girin:", "Profil İsmini Değiştir", lblUsername.Text);
            if (!string.IsNullOrEmpty(newName))
            {
                try
                {
                    using (var con = DbConnection.GetUserConnection())
                    {
                        con.Open();
                        using (var cmd = new SQLiteCommand("UPDATE Users SET DisplayName = @n WHERE Username = @u", con))
                        {
                            cmd.Parameters.AddWithValue("@n", newName);
                            cmd.Parameters.AddWithValue("@u", _username);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    lblUsername.Text = newName;
                    XtraMessageBox.Show("Profil ismi başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pnlSettings.Visible = false;
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblApiSettings_Click(object sender, EventArgs e)
        {
            pnlSettings.Visible = false;
            using (var frm = new FrmApiSettings())
            {
                frm.ShowDialog();
            }
        }

        private void lblExportPdfReport_Click(object sender, EventArgs e)
        {
            pnlSettings.Visible = false;
            try
            {
                string savedPath = PdfReportService.ExportUserActivityReport(_username);
                if (!string.IsNullOrEmpty(savedPath))
                {
                    if (XtraMessageBox.Show("PDF raporu oluşturuldu:\n" + savedPath + "\n\nŞimdi açmak ister misiniz?", "PDF Rapor", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(savedPath) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("PDF oluşturulurken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picProfile_Click(object sender, EventArgs e)
        {
            if (picProfile.Image != null)
            {
                picLargeProfile.Image = picProfile.Image;
                pnlMagnified.Visible = true;
                LayoutHelper.CenterControl(pnlMagnified);
                pnlMagnified.BringToFront();
            }
        }

        private void pnlMagnified_Click(object sender, EventArgs e)
        {
            pnlMagnified.Visible = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }

        private void btnThemeToggle_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme(this);
            btnThemeToggle.Text = ThemeManager.CurrentTheme == ThemeManager.ThemeMode.Dark ? "🌙" : "☀️";
        }
    }
}
