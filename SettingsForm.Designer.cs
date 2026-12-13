namespace FlappyBird.App
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVol;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnResetBest;
        private System.Windows.Forms.Button btnBack;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVol = new System.Windows.Forms.Label();
            this.lblVolumeValue = new System.Windows.Forms.Label();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnResetBest = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).BeginInit();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SETTINGS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblVol
            // 
            this.lblVol.BackColor = System.Drawing.Color.Transparent;
            this.lblVol.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblVol.ForeColor = System.Drawing.Color.White;
            this.lblVol.Location = new System.Drawing.Point(100, 150);
            this.lblVol.Name = "lblVol";
            this.lblVol.Size = new System.Drawing.Size(200, 40);
            this.lblVol.TabIndex = 1;
            this.lblVol.Text = "Volume:";

            // 
            // lblVolumeValue
            // 
            this.lblVolumeValue.BackColor = System.Drawing.Color.Transparent;
            this.lblVolumeValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblVolumeValue.ForeColor = System.Drawing.Color.Gold;
            this.lblVolumeValue.Location = new System.Drawing.Point(400, 150);
            this.lblVolumeValue.Name = "lblVolumeValue";
            this.lblVolumeValue.Size = new System.Drawing.Size(200, 40);
            this.lblVolumeValue.TabIndex = 2;
            this.lblVolumeValue.Text = "80%";
            this.lblVolumeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // trkVolume
            // 
            this.trkVolume.BackColor = System.Drawing.Color.LightSkyBlue;
            this.trkVolume.Location = new System.Drawing.Point(100, 200);
            this.trkVolume.Maximum = 100;
            this.trkVolume.Name = "trkVolume";
            this.trkVolume.Size = new System.Drawing.Size(500, 45);
            this.trkVolume.TabIndex = 3;

            // 
            // lblInfo
            // 
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(100, 300);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(500, 40);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "Current Best: 0";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // btnResetBest
            // 
            this.btnResetBest.BackColor = System.Drawing.Color.LightCoral;
            this.btnResetBest.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnResetBest.Location = new System.Drawing.Point(200, 380);
            this.btnResetBest.Name = "btnResetBest";
            this.btnResetBest.Size = new System.Drawing.Size(300, 60);
            this.btnResetBest.TabIndex = 5;
            this.btnResetBest.Text = "RESET BEST";
            this.btnResetBest.UseVisualStyleBackColor = false;

            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnBack.Location = new System.Drawing.Point(200, 480);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(300, 60);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "BACK";

            // 
            // SettingsForm
            // 
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(700, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblVol);
            this.Controls.Add(this.lblVolumeValue);
            this.Controls.Add(this.trkVolume);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnResetBest);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird - Settings";

            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}