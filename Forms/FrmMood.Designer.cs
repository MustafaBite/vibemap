namespace VibeMap.Forms
{
    partial class FrmMood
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.btnContinue = new DevExpress.XtraEditors.SimpleButton();
            this.pnlCard = new DevExpress.XtraEditors.PanelControl();
            this.flowMoods = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNoteTitle = new DevExpress.XtraEditors.LabelControl();
            this.txtMoodNote = new DevExpress.XtraEditors.MemoEdit();
            this.lblAiHint = new DevExpress.XtraEditors.LabelControl();
            this.btnThemeToggle = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCard)).BeginInit();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoodNote.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Appearance.Options.UseTextOptions = true;
            this.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitle.Location = new System.Drawing.Point(15, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(430, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Bugün nasıl hissediyorsun?";
            // 
            // flowMoods
            // 
            this.flowMoods.Location = new System.Drawing.Point(15, 62);
            this.flowMoods.Name = "flowMoods";
            this.flowMoods.Size = new System.Drawing.Size(430, 220);
            this.flowMoods.TabIndex = 1;
            // 
            // lblNoteTitle
            // 
            this.lblNoteTitle.Location = new System.Drawing.Point(18, 294);
            this.lblNoteTitle.Name = "lblNoteTitle";
            this.lblNoteTitle.Size = new System.Drawing.Size(420, 22);
            this.lblNoteTitle.Text = "İstersen kısaca anlat (Yapay Zeka için):";
            this.lblNoteTitle.TabIndex = 2;
            // 
            // txtMoodNote
            // 
            this.txtMoodNote.Location = new System.Drawing.Point(18, 320);
            this.txtMoodNote.Name = "txtMoodNote";
            this.txtMoodNote.Properties.NullValuePrompt = "Örn: Sınavdan çıktım, çok stresliyim, kafamı dağıtacak bir şey öner...";
            this.txtMoodNote.Size = new System.Drawing.Size(424, 96);
            this.txtMoodNote.TabIndex = 3;
            // 
            // lblAiHint
            // 
            this.lblAiHint.Appearance.Options.UseTextOptions = true;
            this.lblAiHint.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblAiHint.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAiHint.Location = new System.Drawing.Point(18, 424);
            this.lblAiHint.Name = "lblAiHint";
            this.lblAiHint.Size = new System.Drawing.Size(424, 48);
            this.lblAiHint.TabIndex = 4;
            this.lblAiHint.Text = "";
            // 
            // btnContinue
            // 
            this.btnContinue.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnContinue.Appearance.Options.UseFont = true;
            this.btnContinue.Location = new System.Drawing.Point(18, 490);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(424, 46);
            this.btnContinue.TabIndex = 5;
            this.btnContinue.Text = "Öneri Getir";
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // pnlCard
            // 
            this.pnlCard.Controls.Add(this.lblAiHint);
            this.pnlCard.Controls.Add(this.txtMoodNote);
            this.pnlCard.Controls.Add(this.lblNoteTitle);
            this.pnlCard.Controls.Add(this.flowMoods);
            this.pnlCard.Controls.Add(this.btnContinue);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Location = new System.Drawing.Point(270, 45);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(461, 558);
            this.pnlCard.TabIndex = 3;
            // 
            // btnThemeToggle
            // 
            this.btnThemeToggle.Location = new System.Drawing.Point(950, 12);
            this.btnThemeToggle.Name = "btnThemeToggle";
            this.btnThemeToggle.Size = new System.Drawing.Size(38, 35);
            this.btnThemeToggle.TabIndex = 4;
            this.btnThemeToggle.Text = "🌙";
            this.btnThemeToggle.Click += new System.EventHandler(this.btnThemeToggle_Click);
            // 
            // FrmMood
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.btnThemeToggle);
            this.Controls.Add(this.pnlCard);
            this.MinimizeBox = false;
            this.Name = "FrmMood";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VibeMap - Ruh Hali";
            this.Load += new System.EventHandler(this.FrmMood_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlCard)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMoodNote.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.SimpleButton btnContinue;
        private DevExpress.XtraEditors.PanelControl pnlCard;
        private System.Windows.Forms.FlowLayoutPanel flowMoods;
        private DevExpress.XtraEditors.LabelControl lblNoteTitle;
        private DevExpress.XtraEditors.MemoEdit txtMoodNote;
        private DevExpress.XtraEditors.LabelControl lblAiHint;
        private DevExpress.XtraEditors.SimpleButton btnThemeToggle;
    }
}
