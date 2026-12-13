using FlappyBird.Core;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FlappyBird.App
{
    /// <summary>
    /// Главное меню игры: выбор сложности, переход к игре и настройкам, выход.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Конструктор главного меню.
        /// </summary>
        public MainForm()
        {
            try
            {
                InitializeComponent();
                LoadBackground();

                btnEasy.Click += (s, e) =>
                {
                    GameSettings.Difficulty = 1;
                    UpdateButtons();
                };

                btnNormal.Click += (s, e) =>
                {
                    GameSettings.Difficulty = 2;
                    UpdateButtons();
                };

                btnHard.Click += (s, e) =>
                {
                    GameSettings.Difficulty = 3;
                    UpdateButtons();
                };

                btnPlay.Click += (s, e) =>
                {
                    try
                    {
                        Hide();
                        var g = new GameForm();
                        g.FormClosed += (s2, e2) => Show();
                        g.Show();
                    }
                    catch (Exception ex)
                    {
                        Show();
                        MessageBox.Show("Error opening game: " + ex.Message);
                    }
                };

                btnSettings.Click += (s, e) =>
                {
                    try
                    {
                        Hide();
                        var settings = new SettingsForm();
                        settings.FormClosed += (s2, e2) => Show();
                        settings.Show();
                    }
                    catch (Exception ex)
                    {
                        Show();
                        MessageBox.Show("Error opening settings: " + ex.Message);
                    }
                };

                btnExit.Click += (s, e) => Close();
                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Main menu init error: " + ex.Message);
            }
        }

        /// <summary>
        /// Загружает фоновое изображение формы.
        /// </summary>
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
            catch
            {
                // Игнорируем
            }
        }

        /// <summary>
        /// Обновляет цвета кнопок выбора сложности.
        /// </summary>
        private void UpdateButtons()
        {
            try
            {
                btnEasy.BackColor = GameSettings.Difficulty == 1 ? Color.Gold : Color.White;
                btnNormal.BackColor = GameSettings.Difficulty == 2 ? Color.Gold : Color.White;
                btnHard.BackColor = GameSettings.Difficulty == 3 ? Color.Gold : Color.White;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update buttons error: " + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет настройки при закрытии формы.
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                GameSettings.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save settings error: " + ex.Message);
            }

            base.OnFormClosing(e);
        }
    }
}