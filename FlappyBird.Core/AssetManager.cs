using System;
using System.Drawing;
using System.IO;

namespace FlappyBird.Core
{
    /// <summary>
    /// Менеджер ресурсов. Отвечает за загрузку изображений и иконок из файловой системы.
    /// </summary>
    public class AssetManager
    {
        private readonly string _baseDir;

        /// <summary>Дневной фон.</summary>
        public Image ImgBg { get; private set; }

        /// <summary>Ночной фон.</summary>
        public Image ImgBgNight { get; private set; }

        /// <summary>Спрайт земли.</summary>
        public Image ImgGround { get; private set; }

        /// <summary>Спрайт птицы.</summary>
        public Image ImgBird { get; private set; }

        /// <summary>Спрайт верхней трубы.</summary>
        public Image ImgPipeTop { get; private set; }

        /// <summary>Спрайт нижней трубы.</summary>
        public Image ImgPipeBot { get; private set; }

        /// <summary>Иконка приложения.</summary>
        public Icon AppIcon { get; private set; }

        /// <summary>
        /// Инициализирует менеджер и загружает все ресурсы.
        /// </summary>
        public AssetManager()
        {
            _baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
            LoadAll();
        }

        /// <summary>
        /// Загружает все необходимые изображения и иконки.
        /// </summary>
        private void LoadAll()
        {
            ImgBg = LoadImg("back.png");
            ImgBgNight = LoadImg("back_night.png");
            ImgGround = LoadImg("ground.png");
            ImgBird = LoadImg("bird.png");
            ImgPipeTop = LoadImg("pipe_top.png");
            ImgPipeBot = LoadImg("pipe_bottom.png");
            AppIcon = LoadIco("icon.ico");
        }

        /// <summary>
        /// Загружает изображение из папки Image. Если файла нет — возвращает null.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Объект Image или null.</returns>
        public Image LoadImg(string fileName)
        {
            try
            {
                string path = Path.Combine(_baseDir, fileName);

                if (File.Exists(path))
                {
                    return Image.FromFile(path);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Загружает иконку из папки Image. Если файла нет — возвращает null.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Объект Icon или null.</returns>
        public Icon LoadIco(string fileName)
        {
            try
            {
                string path = Path.Combine(_baseDir, fileName);

                if (File.Exists(path))
                {
                    return new Icon(path);
                }
            }
            catch
            {
                // Игнорируем ошибку загрузки иконки
            }

            return null;
        }

        /// <summary>
        /// Возвращает полный путь к звуковому файлу в папке Image.
        /// </summary>
        /// <param name="fileName">Имя звукового файла.</param>
        /// <returns>Полный путь.</returns>
        public string GetSoundPath(string fileName)
        {
            return Path.Combine(_baseDir, fileName);
        }
    }
}