namespace VibeMap.Forms
{
    partial class FrmRecommendation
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
            this.picHero = new DevExpress.XtraEditors.PictureEdit();
            this.lblSourceBadge = new DevExpress.XtraEditors.LabelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblDescription = new DevExpress.XtraEditors.LabelControl();
            this.btnAction = new DevExpress.XtraEditors.SimpleButton();
            this.btnNext = new DevExpress.XtraEditors.SimpleButton();
            this.btnIgnore = new DevExpress.XtraEditors.SimpleButton();
            this.btnWatched = new DevExpress.XtraEditors.SimpleButton();
            this.btnWishlist = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.picHero.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // picHero
            // 
            this.picHero.Dock = System.Windows.Forms.DockStyle.Top;
            this.picHero.Location = new System.Drawing.Point(0, 0);
            this.picHero.Name = "picHero";
            this.picHero.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picHero.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.picHero.Size = new System.Drawing.Size(520, 290);
            this.picHero.TabIndex = 0;
            // 
            // lblSourceBadge
            // 
            this.lblSourceBadge.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSourceBadge.Appearance.Options.UseFont = true;
            this.lblSourceBadge.Appearance.Options.UseTextOptions = true;
            this.lblSourceBadge.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblSourceBadge.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSourceBadge.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSourceBadge.Location = new System.Drawing.Point(0, 290);
            this.lblSourceBadge.Name = "lblSourceBadge";
            this.lblSourceBadge.Padding = new System.Windows.Forms.Padding(0, 8, 0, 2);
            this.lblSourceBadge.Size = new System.Drawing.Size(520, 28);
            this.lblSourceBadge.TabIndex = 1;
            this.lblSourceBadge.Text = "Kaynak: Platform";
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseTextOptions = true;
            this.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitle.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Location = new System.Drawing.Point(0, 318);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(12, 8, 12, 4);
            this.lblTitle.Size = new System.Drawing.Size(520, 62);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Önerilen Başlık";
            // 
            // lblDescription
            // 
            this.lblDescription.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.Appearance.Options.UseFont = true;
            this.lblDescription.Appearance.Options.UseTextOptions = true;
            this.lblDescription.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblDescription.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblDescription.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblDescription.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescription.Location = new System.Drawing.Point(0, 380);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.lblDescription.Size = new System.Drawing.Size(520, 118);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "";
            // 
            // btnAction
            // 
            this.btnAction.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAction.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAction.Appearance.Options.UseFont = true;
            this.btnAction.Location = new System.Drawing.Point(50, 512);
            this.btnAction.Name = "btnAction";
            this.btnAction.Size = new System.Drawing.Size(205, 42);
            this.btnAction.TabIndex = 4;
            this.btnAction.Text = "Hemen Aç";
            this.btnAction.Click += new System.EventHandler(this.btnAction_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnNext.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNext.Appearance.Options.UseFont = true;
            this.btnNext.Location = new System.Drawing.Point(265, 512);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(205, 42);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "Başka Öner ↻";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnIgnore
            // 
            this.btnIgnore.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnIgnore.Location = new System.Drawing.Point(50, 566);
            this.btnIgnore.Name = "btnIgnore";
            this.btnIgnore.Size = new System.Drawing.Size(130, 36);
            this.btnIgnore.TabIndex = 6;
            this.btnIgnore.Text = "Çöp";
            this.btnIgnore.Click += new System.EventHandler(this.btnTrackAction_Click);
            // 
            // btnWatched
            // 
            this.btnWatched.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnWatched.Location = new System.Drawing.Point(195, 566);
            this.btnWatched.Name = "btnWatched";
            this.btnWatched.Size = new System.Drawing.Size(130, 36);
            this.btnWatched.TabIndex = 7;
            this.btnWatched.Text = "İzledim";
            this.btnWatched.Click += new System.EventHandler(this.btnTrackAction_Click);
            // 
            // btnWishlist
            // 
            this.btnWishlist.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnWishlist.Location = new System.Drawing.Point(340, 566);
            this.btnWishlist.Name = "btnWishlist";
            this.btnWishlist.Size = new System.Drawing.Size(130, 36);
            this.btnWishlist.TabIndex = 8;
            this.btnWishlist.Text = "Daha Sonra";
            this.btnWishlist.Click += new System.EventHandler(this.btnTrackAction_Click);
            // 
            // FrmRecommendation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 628);
            this.Controls.Add(this.btnIgnore);
            this.Controls.Add(this.btnWatched);
            this.Controls.Add(this.btnWishlist);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnAction);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSourceBadge);
            this.Controls.Add(this.picHero);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRecommendation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sizin İçin Önerimiz";
            ((System.ComponentModel.ISupportInitialize)(this.picHero.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PictureEdit picHero;
        private DevExpress.XtraEditors.LabelControl lblSourceBadge;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.SimpleButton btnAction;
        private DevExpress.XtraEditors.SimpleButton btnNext;
        private DevExpress.XtraEditors.SimpleButton btnIgnore;
        private DevExpress.XtraEditors.SimpleButton btnWatched;
        private DevExpress.XtraEditors.SimpleButton btnWishlist;
    }
}
