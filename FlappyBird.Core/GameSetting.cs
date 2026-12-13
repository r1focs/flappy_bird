using System;
using System.IO;
using System.Windows.Forms;

namespace FlappyBird.Core
{
    /// <summary>
    /// Глобальные настройки игры (сложность и громкость).
    /// </summary>
    public static class GameSettings
    {
        /// <summary>Текущий уровень сложности (1 - Легко, 2 - Средне, 3 - Сложно).</summary>
        public static int Difficulty = 2;

        private static int _volume = 80;

        /// <summary>
        /// Текущая громкость (от 0 до 100).
        /// При изменении вызывает событие <see cref="VolumeChanged"/>.
        /// </summary>
        public static int Volume
        {
            get => _volume;
            set
            {
                int v = Math.Max(0, Math.Min(100, value));

                if (v == _volume)
                {
                    return;
                }

                _volume = v;
                VolumeChanged?.Invoke();
            }
        }

        /// <summary>
        /// Событие, возникающее при изменении громкости.
        /// </summary>
        public static event Action VolumeChanged;

        /// <summary>
        /// Полный путь к файлу настроек.
        /// </summary>
        private static string SettingsPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.txt");

        /// <summary>
        /// Загружает настройки из файла settings.txt.
        /// </summary>
        public static void Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var lines = File.ReadAllLines(SettingsPath);

                    foreach (var line in lines)
                    {
                        if (line.StartsWith("vol="))
                        {
                            Volume = int.Parse(line.Substring(4));
                        }

                        if (line.StartsWith("diff="))
                        {
                            Difficulty = int.Parse(line.Substring(5));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading settings: " + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет текущие настройки в файл settings.txt.
        /// </summary>
        public static void Save()
        {
            try
            {
                File.WriteAllText(SettingsPath, $"vol={Volume}\ndiff={Difficulty}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving settings: " + ex.Message);
            }
        }

        /// <summary>
        /// Устанавливает громкость (0..100) и оповещает подписчиков.
        /// </summary>
        /// <param name="v">Новое значение громкости.</param>
        public static void SetVolume(int v)
        {
            Volume = v;
        }
    }
}