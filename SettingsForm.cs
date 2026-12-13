using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FlappyBird.Core;

namespace FlappyBird.App
{
    public partial class SettingsForm : Form
    {
        private static string BestPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "best.txt");

        public SettingsForm()
        {
            try
            {
                InitializeComponent();
                LoadBackground();

                trkVolume.Value = GameSettings.Volume;
                lblVolumeValue.Text = GameSettings.Volume + "%";

                int best = 0;
                if (File.Exists(BestPath)) int.TryParse(File.ReadAllText(BestPath), out best);
                lblInfo.Text = "Current Best: " + best;

                trkVolume.ValueChanged += (s, e) =>
                {
                    try
                    {
                        GameSettings.SetVolume(trkVolume.Value); // ключевое изменение
                        lblVolumeValue.Text = GameSettings.Volume + "%";
                    }
                    catch (Exception ex) { MessageBox.Show("Volume change error: " + ex.Message); }
                };

                btnResetBest.Click += (s, e) =>
                {
                    try { File.WriteAllText(BestPath, "0"); lblInfo.Text = "Current Best: 0"; }
                    catch (Exception ex) { MessageBox.Show("Reset error: " + ex.Message); }
                };

                btnBack.Click += (s, e) => Close();
            }
            catch (Exception ex) { MessageBox.Show("Settings init error: " + ex.Message); }
        }

        private void LoadBackground()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", "back.png");
                if (File.Exists(path))
                {
                    BackgroundImage = Image.FromFile(path);
                    BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch { }
        }
    }
}