using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird.Core;

namespace FlappyBird.App
{
    /// <summary>
    /// Главная игровая форма. Отвечает за игровой цикл, отрисовку,
    /// обработку ввода, звук и переходы между состояниями (старт, смерть, рестарт).
    /// </summary>
    public partial class GameForm : Form
    {
        // --- Константы размеров ---
        /// <summary>Ширина клиентской области окна.</summary>
        private const int W = 1000;
        /// <summary>Высота клиентской области окна.</summary>
        private const int H = 900;
        /// <summary>Высота земли (полосы внизу).</summary>
        private const int GroundH = 120;
        /// <summary>Ширина трубы.</summary>
        private const int PipeW = 100;
        /// <summary>Ширина птицы.</summary>
        private const int BirdW = 60;
        /// <summary>Высота птицы.</summary>
        private const int BirdH = 45;
        /// <summary>Фиксированная координата X птицы.</summary>
        private const int BirdX = 200;

        /// <summary>Объект птицы (физика и состояние).</summary>
        private Bird _bird;
        /// <summary>Менеджер препятствий (трубы, монетки, щиты).</summary>
        private PipeManager _pipes;

        /// <summary>Текущий счёт игрока.</summary>
        private int _score = 0;
        /// <summary>Лучший счёт (сохраняется в <c>best.txt</c>).</summary>
        private int _best = 0;
        /// <summary>Счётчик кадров.</summary>
        private int _frame = 0;

        /// <summary>Флаг: игра началась (первый прыжок выполнен).</summary>
        private bool _started = false;
        /// <summary>Флаг: игра окончена.</summary>
        private bool _gameOver = false;

        /// <summary>Y-координата панели Game Over (анимация выезда).</summary>
        private float _panelY = -500f;

        /// <summary>Флаг: активен ли щит у птицы.</summary>
        private bool _hasShield = false;
        /// <summary>Счётчик для смены дня и ночи.</summary>
        private int _dayNightTimer = 0;
        /// <summary>Цвет фона (если нет изображения).</summary>
        private Color _bgColor = Color.LightSkyBlue;
        /// <summary>Флаг: играет ли сейчас звук очка (защита от наложения).</summary>
        private bool _pointPlaying = false;

        /// <summary>Прямоугольник кнопки «RESTART» на панели Game Over.</summary>
        private Rectangle _btnRestart = new Rectangle(350, 580, 300, 70);
        /// <summary>Прямоугольник кнопки «MENU» на панели Game Over.</summary>
        private Rectangle _btnMenu = new Rectangle(350, 680, 300, 70);

        /// <summary>Таймер игрового цикла (≈60 FPS).</summary>
        private Timer _timer = new Timer { Interval = 16 };

        // --- Изображения ---
        /// <summary>Спрайт птицы.</summary>
        private Image imgBird;
        /// <summary>Спрайт верхней трубы.</summary>
        private Image imgPipeTop;
        /// <summary>Спрайт нижней трубы.</summary>
        private Image imgPipeBot;
        /// <summary>Дневной фон.</summary>
        private Image imgBg;
        /// <summary>Ночной фон.</summary>
        private Image imgBgNight;
        /// <summary>Спрайт земли.</summary>
        private Image imgGround;
        /// <summary>Спрайт монетки.</summary>
        private Image imgCoin;
        /// <summary>Спрайт щита.</summary>
        private Image imgShield;
        /// <summary>Иконка приложения.</summary>
        private Icon iconApp;

        // --- Звук (WPF MediaPlayer, полное имя) ---
        /// <summary>Фоновая музыка.</summary>
        private System.Windows.Media.MediaPlayer _music = new System.Windows.Media.MediaPlayer();
        /// <summary>Звук взмаха крыла (прыжок).</summary>
        private System.Windows.Media.MediaPlayer _sndWing = new System.Windows.Media.MediaPlayer();
        /// <summary>Звук столкновения.</summary>
        private System.Windows.Media.MediaPlayer _sndHit = new System.Windows.Media.MediaPlayer();
        /// <summary>Звук начисления очка.</summary>
        private System.Windows.Media.MediaPlayer _sndPoint = new System.Windows.Media.MediaPlayer();
        /// <summary>Звук смерти.</summary>
        private System.Windows.Media.MediaPlayer _sndDie = new System.Windows.Media.MediaPlayer();
        /// <summary>Звук подбора монетки (и щита).</summary>
        private System.Windows.Media.MediaPlayer _sndCoin = new System.Windows.Media.MediaPlayer();

        /// <summary>Путь к папке со звуковыми файлами.</summary>
        private string _audioDir;

        /// <summary>Полный путь к файлу лучшего счёта.</summary>
        private static string BestPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "best.txt");

        /// <summary>
        /// Конструктор игровой формы: инициализирует компоненты, загружает ассеты,
        /// настраивает звук и запускает игровой таймер.
        /// </summary>
        public GameForm()
        {
            try
            {
                ClientSize = new Size(W, H);
                DoubleBuffered = true;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                MaximizeBox = false;
                KeyPreview = true;

                _bird = new Bird(H / 2f);
                _pipes = new PipeManager(H, GroundH);

                // Настройка сложности
                if (GameSettings.Difficulty == 1) { _pipes.PipeSpeed = 5; _pipes.SpawnInterval = 100; _pipes.PipeGap = 280; _bird.Gravity = 0.8f; _bird.JumpForce = -14f; }
                else if (GameSettings.Difficulty == 3) { _pipes.PipeSpeed = 10; _pipes.SpawnInterval = 60; _pipes.PipeGap = 180; _bird.Gravity = 1.2f; _bird.JumpForce = -16f; }
                else { _pipes.PipeSpeed = 8; _pipes.SpawnInterval = 80; _pipes.PipeGap = 220; _bird.Gravity = 1f; _bird.JumpForce = -15f; }

                LoadAssets();
                if (iconApp != null) this.Icon = iconApp;

                if (File.Exists(BestPath)) int.TryParse(File.ReadAllText(BestPath), out _best);

                // Подписка на изменение громкости
                GameSettings.VolumeChanged += ApplyVolume;
                this.FormClosed += (s, e) =>
                {
                    GameSettings.VolumeChanged -= ApplyVolume;
                    DisposeAudio();
                };

                ApplyVolume();

                _timer.Tick += UpdateGame;
                KeyDown += OnKeyDown;
                MouseDown += OnMouseDown;

                PlayMusic();

                _timer.Start();
            }
            catch (Exception ex) { MessageBox.Show("Init error: " + ex.Message); }
        }

        // ---------- Ассеты ----------

        /// <summary>
        /// Загружает все изображения и звуки из папки <c>Image</c>.
        /// Если файл отсутствует — соответствующий ресурс остаётся <c>null</c> (игра не падает).
        /// </summary>
        private void LoadAssets()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
                _audioDir = dir;

                imgBg = LoadImg(dir, "back.png");
                imgBgNight = LoadImg(dir, "back_night.png"); // <-- Ночной фон
                imgGround = LoadImg(dir, "ground.png");
                imgBird = LoadImg(dir, "bird.png");
                imgPipeTop = LoadImg(dir, "pipe_top.png");
                imgPipeBot = LoadImg(dir, "pipe_bottom.png");
                imgCoin = LoadImg(dir, "coin.jpg");
                iconApp = LoadIco(dir, "icon.ico");

                OpenSound(_sndWing, "wing.wav");
                OpenSound(_sndHit, "hit.wav");
                OpenSound(_sndPoint, "point.wav");
                OpenSound(_sndDie, "die.wav");
                OpenSound(_sndCoin, "coin.wav");

                OpenSound(_music, "music.wav");
                _music.MediaEnded += (s, e) =>
                {
                    _music.Position = TimeSpan.Zero;
                    _music.Play();
                };
            }
            catch (Exception ex) { MessageBox.Show("Load error: " + ex.Message); }
        }

        /// <summary>
        /// Загружает изображение из указанной папки. Если файла нет — возвращает <c>null</c>.
        /// </summary>
        private Image LoadImg(string d, string f)
        {
            try { string p = Path.Combine(d, f); return File.Exists(p) ? Image.FromFile(p) : null; }
            catch { return null; }
        }

        /// <summary>
        /// Загружает иконку приложения. Если файла нет — возвращает <c>null</c>.
        /// </summary>
        private Icon LoadIco(string d, string f)
        {
            try
            {
                string p = Path.Combine(d, f);
                if (File.Exists(p)) return new Icon(p);
            }
            catch { }
            return null;
        }

        /// <summary>
        /// Открывает звуковой файл в <see cref="System.Windows.Media.MediaPlayer"/>.
        /// Если файл не найден — ничего не делает.
        /// </summary>
        private void OpenSound(System.Windows.Media.MediaPlayer player, string fileName)
        {
            try
            {
                string p = Path.Combine(_audioDir, fileName);
                if (File.Exists(p))
                    player.Open(new Uri(p));
            }
            catch { }
        }

        // ---------- Громкость ----------

        /// <summary>
        /// Применяет текущую громкость из <see cref="GameSettings.Volume"/> ко всем звукам.
        /// </summary>
        private void ApplyVolume()
        {
            double v = GameSettings.Volume / 100.0;
            _music.Volume = v;
            _sndWing.Volume = v;
            _sndHit.Volume = v;
            _sndPoint.Volume = v;
            _sndDie.Volume = v;
            _sndCoin.Volume = v;
        }

        // ---------- Воспроизведение ----------

        /// <summary>Запускает фоновую музыку с начала.</summary>
        private void PlayMusic()
        {
            try
            {
                _music.Position = TimeSpan.Zero;
                _music.Play();
            }
            catch { }
        }

        /// <summary>Останавливает фоновую музыку.</summary>
        private void StopMusic()
        {
            try { _music.Stop(); } catch { }
        }

        /// <summary>
        /// Проигрывает звуковой эффект с начала.
        /// </summary>
        private void PlaySfx(System.Windows.Media.MediaPlayer player)
        {
            try
            {
                player.Position = TimeSpan.Zero;
                player.Play();
            }
            catch { }
        }

        /// <summary>Освобождает ресурсы всех звуковых плееров.</summary>
        private void DisposeAudio()
        {
            try { _music.Close(); } catch { }
            try { _sndWing.Close(); } catch { }
            try { _sndHit.Close(); } catch { }
            try { _sndPoint.Close(); } catch { }
            try { _sndDie.Close(); } catch { }
            try { _sndCoin.Close(); } catch { }
        }

        // ---------- Ввод ----------

        /// <summary>
        /// Обработчик нажатий клавиш: Escape — выход, Space/Up — прыжок.
        /// </summary>
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) DoJump();
        }

        /// <summary>
        /// Обработчик кликов мыши.
        /// </summary>
        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (_gameOver)
            {
                if (_panelY >= 150)
                {
                    if (_btnRestart.Contains(e.Location)) Restart();
                    else if (_btnMenu.Contains(e.Location)) Close();
                }
            }
            else DoJump();
        }

        /// <summary>
        /// Выполняет прыжок птицы. Если игра окончена — перезапускает игру.
        /// </summary>
        private void DoJump()
        {
            try
            {
                if (_gameOver) { Restart(); return; }
                _started = true;
                _bird.Jump();
                PlaySfx(_sndWing);
            }
            catch (Exception ex) { MessageBox.Show("Jump error: " + ex.Message); }
        }

        /// <summary>
        /// Полностью сбрасывает состояние игры и запускает её заново.
        /// </summary>
        private void Restart()
        {
            try
            {
                _bird.Reset();
                _pipes.Reset();
                _score = 0; _started = false; _gameOver = false;
                _frame = 0; _panelY = -500f;
                _hasShield = false; _dayNightTimer = 0;

                PlayMusic();
                _timer.Start();
            }
            catch (Exception ex) { MessageBox.Show("Restart error: " + ex.Message); }
        }

        // ---------- Игровой цикл ----------

        /// <summary>
        /// Основной игровой цикл: обновляет физику, препятствия, проверяет столкновения,
        /// обрабатывает состояние Game Over и перерисовывает форму.
        /// </summary>
        private void UpdateGame(object sender, EventArgs e)
        {
            try
            {
                // Смена дня и ночи
                _dayNightTimer++;
                if (_dayNightTimer < 800) _bgColor = Color.LightSkyBlue;
                else if (_dayNightTimer < 1600) _bgColor = Color.DarkSlateBlue;
                else _dayNightTimer = 0;

                if (_started && !_gameOver)
                {
                    _bird.Update();

                    int gained = _pipes.Update(_bird.X);
                    _score += gained;

                    if (gained > 0)
                    {
                        if (gained >= 5)
                        {
                            PlaySfx(_sndPoint);
                        }
                        else if (!_pointPlaying)
                        {
                            _pointPlaying = true;
                            PlaySfx(_sndPoint);
                            Task.Run(async () => { await Task.Delay(300); _pointPlaying = false; });
                        }
                    }

                    Rectangle birdRect = new Rectangle(BirdX - BirdW / 2, (int)_bird.Y - BirdH / 2, BirdW, BirdH);

                    // Столкновение с верхом/низом экрана
                    if (_bird.Y - BirdH / 2 < 0 || _bird.Y + BirdH / 2 > H - GroundH)
                    {
                        if (!_hasShield) Die();
                        else _bird.Jump();
                    }
                    else
                    {
                        for (int i = _pipes.Obstacles.Count - 1; i >= 0; i--)
                        {
                            var obs = _pipes.Obstacles[i];

                            if (obs.Type == ObstacleType.Coin)
                            {
                                var coinRect = new Rectangle(obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                                if (birdRect.IntersectsWith(coinRect))
                                {
                                    _score += 10;
                                    _pipes.RemoveObstacle(obs);
                                    PlaySfx(_sndCoin);
                                }
                            }
                            else if (obs.Type == ObstacleType.Shield)
                            {
                                var shieldRect = new Rectangle(obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                                if (birdRect.IntersectsWith(shieldRect))
                                {
                                    _hasShield = true;
                                    _pipes.RemoveObstacle(obs);
                                    PlaySfx(_sndCoin);
                                }
                            }
                            else
                            {
                                var top = new Rectangle(obs.Pos.X, 0, PipeW, obs.Pos.Y);
                                var bot = new Rectangle(obs.Pos.X, obs.Pos.Y + _pipes.PipeGap, PipeW, H - GroundH - (obs.Pos.Y + _pipes.PipeGap));

                                if (birdRect.IntersectsWith(top) || birdRect.IntersectsWith(bot))
                                {
                                    if (_hasShield)
                                    {
                                        _hasShield = false;
                                        _pipes.RemoveObstacle(obs);
                                        PlaySfx(_sndCoin);
                                    }
                                    else
                                    {
                                        Die();
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
                else if (!_started && !_gameOver)
                {
                    // Пока игра не началась — птица плавно покачивается
                    _bird.Reset();
                    _bird.Y = H / 2f + (float)Math.Sin(_frame * 0.05f) * 20f;
                }

                // Состояние Game Over: падение птицы и выезд панели
                if (_gameOver)
                {
                    if (_bird.Y < H - GroundH - BirdH / 2) { _bird.Velocity += _bird.Gravity; _bird.Y += _bird.Velocity; }
                    if (_panelY < 150f) _panelY += 20f;
                }

                _frame++;
                Invalidate();
            }
            catch (Exception ex) { _timer.Stop(); MessageBox.Show("Loop error: " + ex.Message); }
        }

        /// <summary>
        /// Обрабатывает смерть птицы: останавливает музыку, проигрывает звуки,
        /// обновляет лучший счёт и переводит игру в состояние Game Over.
        /// </summary>
        private void Die()
        {
            try
            {
                if (_gameOver) return;
                _gameOver = true;

                StopMusic();
                PlaySfx(_sndHit);

                if (_score > _best)
                {
                    _best = _score;
                    File.WriteAllText(BestPath, _best.ToString());
                }
                Task.Run(async () => { await Task.Delay(300); PlaySfx(_sndDie); });
            }
            catch (Exception ex) { MessageBox.Show("Die error: " + ex.Message); }
        }

        // ---------- Отрисовка ----------

        /// <summary>
        /// Отрисовывает всё содержимое игрового окна: фон, землю, препятствия,
        /// птицу, счёт, подсказки и панель Game Over.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                // --- Отрисовка фона (день / ночь) ---
                Image currentBg = imgBg;
                if (_dayNightTimer >= 800 && imgBgNight != null)
                {
                    currentBg = imgBgNight;
                }

                if (currentBg != null)
                {
                    g.DrawImage(currentBg, 0, 0, W, H);
                }
                else
                {
                    using (var b = new SolidBrush(_bgColor)) g.FillRectangle(b, 0, 0, W, H);
                }

                // Земля
                if (imgGround != null)
                    g.DrawImage(imgGround, 0, H - GroundH, W, GroundH);

                // Препятствия
                foreach (var obs in _pipes.Obstacles)
                {
                    if (obs.Type == ObstacleType.Pipe)
                    {
                        if (imgPipeTop != null)
                            g.DrawImage(imgPipeTop, obs.Pos.X, 0, PipeW, obs.Pos.Y);
                        else
                            using (var b = new SolidBrush(Color.Green))
                                g.FillRectangle(b, obs.Pos.X, 0, PipeW, obs.Pos.Y);

                        int bottomH = H - GroundH - (obs.Pos.Y + _pipes.PipeGap);
                        if (imgPipeBot != null)
                            g.DrawImage(imgPipeBot, obs.Pos.X, obs.Pos.Y + _pipes.PipeGap, PipeW, bottomH);
                        else
                            using (var b = new SolidBrush(Color.Green))
                                g.FillRectangle(b, obs.Pos.X, obs.Pos.Y + _pipes.PipeGap, PipeW, bottomH);
                    }
                    else if (obs.Type == ObstacleType.Coin)
                    {
                        int coinSize = 100;
                        int offset = (PipeW - coinSize) / 2;
                        using (var b = new SolidBrush(Color.Gold))
                            g.FillEllipse(b, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                        using (var p = new Pen(Color.Orange, 3))
                            g.DrawEllipse(p, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                    }
                    else if (obs.Type == ObstacleType.Shield)
                    {
                        using (var b = new SolidBrush(Color.Cyan))
                            g.FillEllipse(b, obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                        using (var p = new Pen(Color.Blue, 3))
                            g.DrawEllipse(p, obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                    }
                }

                // Птица (с поворотом и щитом)
                var state = g.Save();
                g.TranslateTransform(BirdX, _bird.Y);
                float angle = _bird.Velocity * 4f;
                if (angle < -25f) angle = -25f; if (angle > 90f) angle = 90f;
                g.RotateTransform(angle);

                if (_hasShield)
                {
                    using (var b = new SolidBrush(Color.FromArgb(100, 0, 150, 255)))
                        g.FillEllipse(b, -BirdW, -BirdH, BirdW * 2, BirdH * 2);
                    using (var p = new Pen(Color.Cyan, 2))
                        g.DrawEllipse(p, -BirdW, -BirdH, BirdW * 2, BirdH * 2);
                }

                if (imgBird != null)
                    g.DrawImage(imgBird, -BirdW / 2, -BirdH / 2, BirdW, BirdH);
                g.Restore(state);

                // Счёт
                using (var f = new Font("Segoe UI", 50, FontStyle.Bold))
                {
                    string s = _score.ToString();
                    g.DrawString(s, f, Brushes.Black, W / 2 - g.MeasureString(s, f).Width / 2 + 3, 43);
                    g.DrawString(s, f, Brushes.White, W / 2 - g.MeasureString(s, f).Width / 2, 40);
                }

                // Подсказка в начале
                if (!_started && !_gameOver)
                    DrawCenter(g, "Space / Click to Jump", new Font("Segoe UI", 24, FontStyle.Bold), H / 2 + 150, Color.White);

                // Панель Game Over
                if (_gameOver && _panelY > -200) DrawPanel(g);
            }
            catch (Exception ex) { MessageBox.Show("Paint error: " + ex.Message); }
        }

        /// <summary>
        /// Рисует панель Game Over с итоговым счётом, лучшим счётом и кнопками.
        /// </summary>
        private void DrawPanel(Graphics g)
        {
            try
            {
                int px = (W - 600) / 2, py = (int)_panelY, pw = 600, ph = 600;
                using (var b = new SolidBrush(Color.FromArgb(222, 216, 149))) g.FillRectangle(b, px, py, pw, ph);
                using (var p = new Pen(Color.FromArgb(84, 56, 71), 8)) g.DrawRectangle(p, px, py, pw, ph);

                DrawCenter(g, "GAME OVER", new Font("Segoe UI", 44, FontStyle.Bold), py + 40, Color.Orange);
                DrawCenter(g, "SCORE", new Font("Segoe UI", 24, FontStyle.Bold), py + 140, Color.Orange);
                DrawCenter(g, _score.ToString(), new Font("Segoe UI", 44, FontStyle.Bold), py + 180, Color.White);
                DrawCenter(g, "BEST", new Font("Segoe UI", 24, FontStyle.Bold), py + 260, Color.Orange);
                DrawCenter(g, _best.ToString(), new Font("Segoe UI", 44, FontStyle.Bold), py + 300, Color.White);

                DrawButton(g, _btnRestart, "RESTART", Color.Orange);
                DrawButton(g, _btnMenu, "MENU", Color.FromArgb(240, 128, 128));
            }
            catch (Exception ex) { MessageBox.Show("Panel error: " + ex.Message); }
        }

        /// <summary>
        /// Рисует кнопку с текстом по заданному прямоугольнику.
        /// </summary>
        private void DrawButton(Graphics g, Rectangle r, string text, Color bg)
        {
            try
            {
                using (var b = new SolidBrush(bg)) g.FillRectangle(b, r);
                using (var p = new Pen(Color.FromArgb(84, 56, 71), 6)) g.DrawRectangle(p, r);
                using (var f = new Font("Segoe UI", 24, FontStyle.Bold))
                {
                    var sz = g.MeasureString(text, f);
                    g.DrawString(text, f, Brushes.White, r.X + r.Width / 2 - sz.Width / 2, r.Y + r.Height / 2 - sz.Height / 2);
                }
            }
            catch (Exception ex) { MessageBox.Show("Button error: " + ex.Message); }
        }

        /// <summary>
        /// Рисует текст по центру формы с тенью.
        /// </summary>
        private void DrawCenter(Graphics g, string text, Font f, float y, Color c)
        {
            try
            {
                var sz = g.MeasureString(text, f);
                g.DrawString(text, f, Brushes.Black, W / 2 - sz.Width / 2 + 4, y + 4);
                using (var b = new SolidBrush(c)) g.DrawString(text, f, b, W / 2 - sz.Width / 2, y);
            }
            catch (Exception ex) { MessageBox.Show("Text error: " + ex.Message); }
        }
    }
}