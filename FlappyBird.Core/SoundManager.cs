using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using WpfMediaPlayer = System.Windows.Media.MediaPlayer;

namespace FlappyBird.Core
{
    /// <summary>
    /// Менеджер звука. Отвечает за воспроизведение фоновой музыки и звуковых эффектов.
    /// Использует WPF MediaPlayer для всех звуков, что позволяет регулировать их громкость.
    /// </summary>
    public class SoundManager : IDisposable
    {
        private readonly AssetManager _assets;

        /// <summary>Плеер для фоновой музыки.</summary>
        private WpfMediaPlayer _music;

        /// <summary>Звук взмаха крыла (прыжок).</summary>
        private WpfMediaPlayer _sndWing;

        /// <summary>Звук столкновения.</summary>
        private WpfMediaPlayer _sndHit;

        /// <summary>Звук начисления очка (используется также для монеток и щитов).</summary>
        private WpfMediaPlayer _sndPoint;

        /// <summary>Звук смерти.</summary>
        private WpfMediaPlayer _sndDie;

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
            _music = LoadSnd("music.wav", true);
            _sndWing = LoadSnd("wing.wav", false);
            _sndHit = LoadSnd("hit.wav", false);
            _sndPoint = LoadSnd("point.wav", false);
            _sndDie = LoadSnd("die.wav", false);
        }

        /// <summary>
        /// Загружает звук через MediaPlayer и ждет его полной загрузки.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <param name="loop">Нужно ли зацикливать звук.</param>
        /// <returns>Экземпляр MediaPlayer или null.</returns>
        private WpfMediaPlayer LoadSnd(string fileName, bool loop)
        {
            try
            {
                string path = _assets.GetSoundPath(fileName);

                if (!File.Exists(path))
                {
                    Debug.WriteLine("Файл не найден: " + fileName);
                    return null;
                }

                var player = new WpfMediaPlayer();
                player.Open(new Uri(path));
                player.Volume = GameSettings.Volume / 100.0;

                // Ждем, пока файл загрузится (для коротких звуков это критично)
                int timeout = 0;
                while (!player.NaturalDuration.HasTimeSpan && timeout < 50)
                {
                    Thread.Sleep(10);
                    timeout++;
                }

                if (loop)
                {
                    player.MediaEnded += (s, e) =>
                    {
                        player.Position = TimeSpan.Zero;
                        player.Play();
                    };
                }

                return player;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки звука {fileName}: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Применяет текущее значение громкости из настроек ко всем звукам.
        /// </summary>
        public void UpdateVolume()
        {
            double v = GameSettings.Volume / 100.0;

            if (_music != null) _music.Volume = v;
            if (_sndWing != null) _sndWing.Volume = v;
            if (_sndHit != null) _sndHit.Volume = v;
            if (_sndPoint != null) _sndPoint.Volume = v;
            if (_sndDie != null) _sndDie.Volume = v;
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

        /// <summary>Проигрывает звук взмаха крыла.</summary>
        public void PlayWing() => PlaySfx(_sndWing);

        /// <summary>Проигрывает звук столкновения.</summary>
        public void PlayHit() => PlaySfx(_sndHit);

        /// <summary>Проигрывает звук смерти.</summary>
        public void PlayDie() => PlaySfx(_sndDie);

        /// <summary>Проигрывает звук начисления очка.</summary>
        public void PlayPoint() => PlaySfx(_sndPoint);

        /// <summary>Проигрывает звук подбора монетки или щита.</summary>
        public void PlayCoin() => PlaySfx(_sndPoint);

        /// <summary>
        /// Внутренний метод для воспроизведения звукового эффекта.
        /// </summary>
        private void PlaySfx(WpfMediaPlayer player)
        {
            if (player == null)
            {
                return;
            }

            try
            {
                player.Stop();
                player.Position = TimeSpan.Zero;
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
            catch (Exception ex) { Debug.WriteLine("Ошибка Close _music: " + ex.Message); }

            try { _sndWing?.Close(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Close _sndWing: " + ex.Message); }

            try { _sndHit?.Close(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Close _sndHit: " + ex.Message); }

            try { _sndPoint?.Close(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Close _sndPoint: " + ex.Message); }

            try { _sndDie?.Close(); }
            catch (Exception ex) { Debug.WriteLine("Ошибка Close _sndDie: " + ex.Message); }
        }
    }
}