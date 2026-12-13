using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using WpfMediaPlayer = System.Windows.Media.MediaPlayer;

namespace FlappyBird.Core
{
    /// <summary>
    /// Менеджер звука. Отвечает за воспроизведение фоновой музыки и звуковых эффектов.
    /// Для музыки используется WPF MediaPlayer, для эффектов — WinForms SoundPlayer.
    /// </summary>
    public class SoundManager : IDisposable
    {
        private readonly AssetManager _assets;

        /// <summary>Плеер для фоновой музыки.</summary>
        private WpfMediaPlayer _music;

        /// <summary>Звук взмаха крыла (прыжок).</summary>
        private SoundPlayer _sndWing;

        /// <summary>Звук столкновения.</summary>
        private SoundPlayer _sndHit;

        /// <summary>Звук начисления очка (используется также для монеток и щитов).</summary>
        private SoundPlayer _sndPoint;

        /// <summary>Звук смерти.</summary>
        private SoundPlayer _sndDie;

        /// <summary>
        /// Инициализирует менеджер звуков и загружает все аудиофайлы.
        /// </summary>
        /// <param name="assets">Менеджер ресурсов для получения полных путей к файлам.</param>
        public SoundManager(AssetManager assets)
        {
            _assets = assets;
            LoadSounds();
        }

        /// <summary>
        /// Загружает фоновую музыку и звуковые эффекты.
        /// </summary>
        private void LoadSounds()
        {
            try
            {
                string musicPath = _assets.GetSoundPath("music.wav");

                if (File.Exists(musicPath))
                {
                    _music = new WpfMediaPlayer();
                    _music.Open(new Uri(musicPath));
                    _music.Volume = GameSettings.Volume / 100.0;

                    _music.MediaEnded += (s, e) =>
                    {
                        _music.Position = TimeSpan.Zero;
                        _music.Play();
                    };
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка загрузки музыки: " + ex.Message);
            }

            // Загрузка эффектов через SoundPlayer
            _sndWing = LoadSfx("wing.wav");
            _sndHit = LoadSfx("hit.wav");
            _sndPoint = LoadSfx("point.wav");
            _sndDie = LoadSfx("die.wav");
        }

        /// <summary>
        /// Загружает звуковой эффект из файла и кэширует его в память.
        /// </summary>
        /// <param name="fileName">Имя звукового файла.</param>
        /// <returns>Экземпляр SoundPlayer или null, если файл не найден или поврежден.</returns>
        private SoundPlayer LoadSfx(string fileName)
        {
            try
            {
                string path = _assets.GetSoundPath(fileName);

                if (!File.Exists(path))
                {
                    Debug.WriteLine("Файл не найден: " + fileName);
                    return null;
                }

                var player = new SoundPlayer(path);
                player.Load(); 

                return player;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки эффекта {fileName}: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Применяет текущее значение громкости из настроек к фоновой музыке.
        /// </summary>
        public void UpdateVolume()
        {
            if (_music != null)
            {
                _music.Volume = GameSettings.Volume / 100.0;
            }
        }

        /// <summary>
        /// Запускает фоновую музыку с начала.
        /// </summary>
        public void PlayMusic()
        {
            try
            {
                if (_music != null)
                {
                    _music.Position = TimeSpan.Zero;
                    _music.Play();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка воспроизведения музыки: " + ex.Message);
            }
        }

        /// <summary>
        /// Останавливает фоновую музыку.
        /// </summary>
        public void StopMusic()
        {
            try
            {
                _music?.Stop();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка остановки музыки: " + ex.Message);
            }
        }

        /// <summary>
        /// Проигрывает звук взмаха крыла.
        /// </summary>
        public void PlayWing()
        {
            PlaySfx(_sndWing);
        }

        /// <summary>
        /// Проигрывает звук столкновения.
        /// </summary>
        public void PlayHit()
        {
            PlaySfx(_sndHit);
        }

        /// <summary>
        /// Проигрывает звук смерти.
        /// </summary>
        public void PlayDie()
        {
            PlaySfx(_sndDie);
        }

        /// <summary>
        /// Проигрывает звук начисления очка (пролёт трубы).
        /// </summary>
        public void PlayPoint()
        {
            PlaySfx(_sndPoint);
        }

        /// <summary>
        /// Проигрывает звук подбора монетки или щита.
        /// Использует тот же файл, что и начисление очка (point.wav).
        /// </summary>
        public void PlayCoin()
        {
            PlaySfx(_sndPoint);
        }

        /// <summary>
        /// Внутренний метод для воспроизведения короткого звукового эффекта.
        /// </summary>
        /// <param name="player">Экземпляр SoundPlayer.</param>
        private void PlaySfx(SoundPlayer player)
        {
            if (player == null)
            {
                return;
            }

            try
            {
                player.Stop();
                player.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка воспроизведения эффекта: " + ex.Message);
            }
        }

        /// <summary>
        /// Освобождает все занятые аудиоресурсы.
        /// </summary>
        public void Dispose()
        {
            try { _music?.Close(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка закрытия музыки: " + ex.Message); }

            try { _sndWing?.Dispose(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Dispose _sndWing: " + ex.Message); }

            try { _sndHit?.Dispose(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Dispose _sndHit: " + ex.Message); }

            try { _sndPoint?.Dispose(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Dispose _sndPoint: " + ex.Message); }

            try { _sndDie?.Dispose(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Dispose _sndDie: " + ex.Message); }
        }
    }
}