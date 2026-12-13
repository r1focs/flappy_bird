using System;
using System.IO;
using System.Media;

namespace FlappyBird.Core
{
    /// <summary>
    /// Менеджер звука. Отвечает за воспроизведение музыки и эффектов.
    /// </summary>
    public class SoundManager : IDisposable
    {
        private readonly AssetManager _assets;

        private SoundPlayer _music;
        private SoundPlayer _sndWing;
        private SoundPlayer _sndHit;
        private SoundPlayer _sndPoint;
        private SoundPlayer _sndDie;
        private SoundPlayer _sndCoin;

        /// <summary>
        /// Инициализирует менеджер звуков и загружает файлы.
        /// </summary>
        /// <param name="assets">Менеджер ресурсов для получения путей.</param>
        public SoundManager(AssetManager assets)
        {
            _assets = assets;
            LoadSounds();
        }

        /// <summary>
        /// Загружает звуковые файлы.
        /// </summary>
        private void LoadSounds()
        {
            _music = LoadSnd("music.wav");
            _sndWing = LoadSnd("wing.wav");
            _sndHit = LoadSnd("hit.wav");
            _sndPoint = LoadSnd("point.wav");
            _sndDie = LoadSnd("die.wav");
            _sndCoin = LoadSnd("coin.wav");
        }

        /// <summary>
        /// Вспомогательный метод для загрузки одного звука.
        /// </summary>
        private SoundPlayer LoadSnd(string fileName)
        {
            try
            {
                string path = _assets.GetSoundPath(fileName);

                if (!File.Exists(path))
                {
                    return null;
                }

                var s = new SoundPlayer(path);
                s.LoadAsync();

                return s;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Проигрывает фоновую музыку.</summary>
        public void PlayMusic()
        {
            try
            {
                _music?.PlayLooping();
            }
            catch
            {
                // Игнорируем
            }
        }

        /// <summary>Останавливает фоновую музыку.</summary>
        public void StopMusic()
        {
            try
            {
                _music?.Stop();
            }
            catch
            {
                // Игнорируем
            }
        }

        /// <summary>Проигрывает звук взмаха крыла.</summary>
        public void PlayWing()
        {
            PlaySfx(_sndWing);
        }

        /// <summary>Проигрывает звук столкновения.</summary>
        public void PlayHit()
        {
            PlaySfx(_sndHit);
        }

        /// <summary>Проигрывает звук очка.</summary>
        public void PlayPoint()
        {
            PlaySfx(_sndPoint);
        }

        /// <summary>Проигрывает звук смерти.</summary>
        public void PlayDie()
        {
            PlaySfx(_sndDie);
        }

        /// <summary>Проигрывает звук монетки (или щита).</summary>
        public void PlayCoin()
        {
            PlaySfx(_sndCoin);
        }

        /// <summary>
        /// Внутренний метод воспроизведения эффекта.
        /// </summary>
        private void PlaySfx(SoundPlayer player)
        {
            try
            {
                if (player == null)
                {
                    return;
                }

                player.Stop();
                player.Play();
            }
            catch
            {
                // Игнорируем
            }
        }

        /// <summary>
        /// Освобождает ресурсы звуковых плееров.
        /// </summary>
        public void Dispose()
        {
            try { _music?.Dispose(); } catch { }
            try { _sndWing?.Dispose(); } catch { }
            try { _sndHit?.Dispose(); } catch { }
            try { _sndPoint?.Dispose(); } catch { }
            try { _sndDie?.Dispose(); } catch { }
            try { _sndCoin?.Dispose(); } catch { }
        }
    }
}