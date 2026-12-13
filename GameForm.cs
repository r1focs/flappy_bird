using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird.Core;

namespace FlappyBird.App
{
    /// <summary>
    /// Главная игровая форма (контроллер). Управляет игровым циклом и связывает модули.
    /// </summary>
    public partial class GameForm : Form
    {
        private const int W = 1000;
        private const int H = 900;
        private const int GroundH = 120;
        private const int PipeW = 100;
        private const int BirdW = 60;
        private const int BirdH = 45;
        private const int BirdX = 200;

        /// <summary>Объект птицы (физика и состояние).</summary>
        private Bird _bird;

        /// <summary>Менеджер препятствий.</summary>
        private PipeManager _pipes;

        /// <summary>Менеджер ресурсов (картинки, иконки).</summary>
        private AssetManager _assets;

        /// <summary>Менеджер звука.</summary>
        private SoundManager _sound;

        /// <summary>Рендерер для отрисовки кадра.</summary>
        private GameRenderer _renderer;

        /// <summary>Текущий счёт игрока.</summary>
        private int _score = 0;

        /// <summary>Лучший счёт игрока.</summary>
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

        /// <summary>Таймер игрового цикла.</summary>
        private Timer _timer = new Timer { Interval = 16 };

        /// <summary>Полный путь к файлу лучшего счёта.</summary>
        private static string BestPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "best.txt");

        /// <summary>
        /// Конструктор игровой формы.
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

                _assets = new AssetManager();
                _sound = new SoundManager(_assets);
                _renderer = new GameRenderer(_assets, W, H, GroundH, PipeW, BirdW, BirdH, BirdX);

                if (_assets.AppIcon != null)
                {
                    this.Icon = _assets.AppIcon;
                }

                _bird = new Bird(H / 2f);
                _pipes = new PipeManager(H, GroundH);

                if (GameSettings.Difficulty == 1)
                {
                    _pipes.PipeSpeed = 5;
                    _pipes.SpawnInterval = 100;
                    _pipes.PipeGap = 280;
                    _bird.Gravity = 0.8f;
                    _bird.JumpForce = -14f;
                }
                else if (GameSettings.Difficulty == 3)
                {
                    _pipes.PipeSpeed = 10;
                    _pipes.SpawnInterval = 60;
                    _pipes.PipeGap = 180;
                    _bird.Gravity = 1.2f;
                    _bird.JumpForce = -16f;
                }
                else
                {
                    _pipes.PipeSpeed = 8;
                    _pipes.SpawnInterval = 80;
                    _pipes.PipeGap = 220;
                    _bird.Gravity = 1f;
                    _bird.JumpForce = -15f;
                }

                if (File.Exists(BestPath))
                {
                    int.TryParse(File.ReadAllText(BestPath), out _best);
                }

                GameSettings.VolumeChanged += _sound.UpdateVolume;

                this.FormClosed += (s, e) =>
                {
                    GameSettings.VolumeChanged -= _sound.UpdateVolume;
                    _sound.Dispose();
                };

                _timer.Tick += UpdateGame;
                KeyDown += OnKeyDown;
                MouseDown += OnMouseDown;

                _sound.PlayMusic();
                _timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Init error: " + ex.Message);
                Debug.WriteLine("Ошибка инициализации GameForm: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик нажатий клавиш.
        /// </summary>
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                DoJump();
            }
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
                    if (_renderer.IsRestartClicked(e.Location))
                    {
                        Restart();
                    }
                    else if (_renderer.IsMenuClicked(e.Location))
                    {
                        Close();
                    }
                }
            }
            else
            {
                DoJump();
            }
        }

        /// <summary>
        /// Выполняет прыжок птицы или перезапуск.
        /// </summary>
        private void DoJump()
        {
            if (_gameOver)
            {
                Restart();
                return;
            }

            _started = true;
            _bird.Jump();
            _sound.PlayWing();
        }

        /// <summary>
        /// Перезапускает игру.
        /// </summary>
        private void Restart()
        {
            _bird.Reset();
            _pipes.Reset();

            _score = 0;
            _started = false;
            _gameOver = false;
            _frame = 0;
            _panelY = -500f;
            _hasShield = false;
            _dayNightTimer = 0;

            _sound.PlayMusic();
            _timer.Start();
        }

        /// <summary>
        /// Основной игровой цикл.
        /// </summary>
        private void UpdateGame(object sender, EventArgs e)
        {
            try
            {
                _dayNightTimer++;

                if (_dayNightTimer >= 1600)
                {
                    _dayNightTimer = 0;
                }

                if (_started && !_gameOver)
                {
                    _bird.Update();

                    int gained = _pipes.Update(_bird.X);
                    _score += gained;

                    if (gained > 0 && !_pointPlaying)
                    {
                        _pointPlaying = true;
                        _sound.PlayPoint();
                        Task.Run(async () =>
                        {
                            await Task.Delay(300);
                            _pointPlaying = false;
                        });
                    }

                    Rectangle birdRect = new Rectangle(BirdX - BirdW / 2, (int)_bird.Y - BirdH / 2, BirdW, BirdH);

                    if (_bird.Y - BirdH / 2 < 0 || _bird.Y + BirdH / 2 > H - GroundH)
                    {
                        if (!_hasShield)
                        {
                            Die();
                        }
                        else
                        {
                            _bird.Jump();
                        }
                    }
                    else
                    {
                        CheckCollisions(birdRect);
                    }
                }
                else if (!_started && !_gameOver)
                {
                    _bird.Reset();
                    _bird.Y = H / 2f + (float)Math.Sin(_frame * 0.05f) * 20f;
                }

                if (_gameOver)
                {
                    if (_bird.Y < H - GroundH - BirdH / 2)
                    {
                        _bird.Velocity += _bird.Gravity;
                        _bird.Y += _bird.Velocity;
                    }

                    if (_panelY < 150f)
                    {
                        _panelY += 20f;
                    }
                }

                _frame++;
                Invalidate();
            }
            catch (Exception ex)
            {
                _timer.Stop();
                MessageBox.Show("Loop error: " + ex.Message);
                Debug.WriteLine("Ошибка в игровом цикле: " + ex.Message);
            }
        }

        /// <summary>
        /// Проверяет столкновения птицы с препятствиями и лутом.
        /// </summary>
        /// <param name="birdRect">Прямоугольник птицы.</param>
        private void CheckCollisions(Rectangle birdRect)
        {
            for (int i = _pipes.Obstacles.Count - 1; i >= 0; i--)
            {
                var obs = _pipes.Obstacles[i];

                if (obs.Type == ObstacleType.Coin)
                {
                    if (birdRect.IntersectsWith(new Rectangle(obs.Pos.X, obs.Pos.Y, PipeW, PipeW)))
                    {
                        _score += 10;
                        _pipes.RemoveObstacle(obs);
                        _sound.PlayCoin();
                    }
                }
                else if (obs.Type == ObstacleType.Shield)
                {
                    if (birdRect.IntersectsWith(new Rectangle(obs.Pos.X, obs.Pos.Y, PipeW, PipeW)))
                    {
                        _hasShield = true;
                        _pipes.RemoveObstacle(obs);
                        _sound.PlayCoin(); 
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
                            _sound.PlayCoin(); 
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

        /// <summary>
        /// Обрабатывает смерть птицы.
        /// </summary>
        private void Die()
        {
            if (_gameOver)
            {
                return;
            }

            _gameOver = true;

            _sound.StopMusic();

            _sound.PlayHit();

            if (_score > _best)
            {
                _best = _score;
                try
                {
                    File.WriteAllText(BestPath, _best.ToString());
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Ошибка сохранения лучшего счёта: " + ex.Message);
                }
            }

            Task.Run(async () =>
            {
                await Task.Delay(300);

                this.Invoke(new Action(() =>
                {
                    _sound.PlayDie();
                }));
            });
        }

        /// <summary>
        /// Отрисовка кадра через рендерер.
        /// </summary>
        /// <param name="e">Аргументы события Paint.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                bool isNight = _dayNightTimer >= 800;

                _renderer.Draw(
                    e.Graphics,
                    _bird,
                    _pipes,
                    _hasShield,
                    _started,
                    _gameOver,
                    _panelY,
                    _score,
                    _best,
                    isNight,
                    _bgColor
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Paint error: " + ex.Message);
                Debug.WriteLine("Ошибка отрисовки: " + ex.Message);
            }
        }
    }
}