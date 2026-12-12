using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        /// <summary>Текущая громкость (от 0 до 100).</summary>
        public static int Volume = 80;

        /// <summary>
        /// Событие: громкость изменилась. На него подписывается GameForm,
        /// чтобы менять громкость музыки «на лету».
        /// </summary>
        public static event Action VolumeChanged;

        /// <summary> 
        /// Загружает настройки из файла settings.txt.
        /// </summary>
        public static void Load()
        {
            try
            {
                if (File.Exists("settings.txt"))
                {
                    var lines = File.ReadAllLines("settings.txt");
                    foreach (var line in lines)
                    {
                        if (line.StartsWith("vol=")) Volume = int.Parse(line.Substring(4));
                        if (line.StartsWith("diff=")) Difficulty = int.Parse(line.Substring(5));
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
                File.WriteAllText("settings.txt", $"vol={Volume}\ndiff={Difficulty}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving settings: " + ex.Message);
            }
        }

        /// <summary>
        /// Устанавливает громкость (0..100) и оповещает подписчиков.
        /// </summary>
        public static void SetVolume(int v)
        {
            Volume = Math.Max(0, Math.Min(100, v));
            VolumeChanged?.Invoke();
        }
    }
}