using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlappyBird.Core;

namespace FlappyBird.App
{
    public partial class GameForm : Form
    {
        // УВЕЛИЧЕННЫЕ КОНСТАНТЫ
        private const int W = 1000, H = 900, GroundH = 120, PipeW = 100, BirdW = 60, BirdH = 45, BirdX = 200;

        private Bird _bird;
        private PipeManager _pipes;
        private int _score = 0, _best = 0, _frame = 0;
        private bool _started = false, _gameOver = false;
        private float _panelY = -500f;

        private bool _hasShield = false;
        private int _dayNightTimer = 0;
        private Color _bgColor = Color.LightSkyBlue;
        private bool _pointPlaying = false;

        // Сдвинули кнопки под новый размер
        private Rectangle _btnRestart = new Rectangle(350, 580, 300, 70);
        private Rectangle _btnMenu = new Rectangle(350, 680, 300, 70);

        private Timer _timer = new Timer { Interval = 16 };

        private Image imgBird, imgPipeTop, imgPipeBot, imgBg, imgGround, imgCoin, imgShield;
        private Icon iconApp;
        private SoundPlayer sndWing, sndHit, sndPoint, sndDie, sndCoin, sndShield, sndMusic;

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

                if (GameSettings.Difficulty == 1) { _pipes.PipeSpeed = 5; _pipes.SpawnInterval = 100; _pipes.PipeGap = 280; _bird.Gravity = 0.8f; _bird.JumpForce = -14f; }
                else if (GameSettings.Difficulty == 3) { _pipes.PipeSpeed = 10; _pipes.SpawnInterval = 60; _pipes.PipeGap = 180; _bird.Gravity = 1.2f; _bird.JumpForce = -16f; }
                else { _pipes.PipeSpeed = 8; _pipes.SpawnInterval = 80; _pipes.PipeGap = 220; _bird.Gravity = 1f; _bird.JumpForce = -15f; }

                LoadAssets();
                if (iconApp != null) this.Icon = iconApp;
                if (File.Exists("best.txt")) int.TryParse(File.ReadAllText("best.txt"), out _best);

                _timer.Tick += UpdateGame;
                KeyDown += OnKeyDown;
                MouseDown += OnMouseDown;

                try { sndMusic?.PlayLooping(); } catch { }

                _timer.Start();
            }
            catch (Exception ex) { MessageBox.Show("Init error: " + ex.Message); }
        }

        private void LoadAssets()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
                if (imgBg == null) imgBg = LoadImg(dir, "back.png");
                if (imgGround == null) imgGround = LoadImg(dir, "ground.png");
                if (imgBird == null) imgBird = LoadImg(dir, "bird.png");
                if (imgPipeTop == null) imgPipeTop = LoadImg(dir, "pipe_top.png");
                if (imgPipeBot == null) imgPipeBot = LoadImg(dir, "pipe_bottom.png");
                if (imgCoin == null) imgCoin = LoadImg(dir, "coin.jpg");
                iconApp = LoadIco(dir, "icon.ico");
                sndWing = LoadSnd(dir, "wing.wav");
                sndHit = LoadSnd(dir, "hit.wav");
                sndPoint = LoadSnd(dir, "point.wav");
                sndDie = LoadSnd(dir, "die.wav");
                sndCoin = LoadSnd(dir, "coin.wav");
                sndMusic = LoadSnd(dir, "music.wav");
            }
            catch (Exception ex) { MessageBox.Show("Load error: " + ex.Message); }
        }

        private Image LoadImg(string d, string f)
        {
            try { string p = Path.Combine(d, f); return File.Exists(p) ? Image.FromFile(p) : null; }
            catch { return null; }
        }
        private Icon LoadIco(string d, string f)
        {
            try
            {
                string p = Path.Combine(d, f);
                if (File.Exists(p))
                    return new Icon(p);
            }
            catch { }
            return null;
        }
        private SoundPlayer LoadSnd(string d, string f)
        {
            try { string p = Path.Combine(d, f); if (!File.Exists(p)) return null; var s = new SoundPlayer(p); s.LoadAsync(); return s; }
            catch { return null; }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) DoJump();
        }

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

        private void DoJump()
        {
            try
            {
                if (_gameOver) { Restart(); return; }
                _started = true;
                _bird.Jump();
                sndWing?.Play();
            }
            catch (Exception ex) { MessageBox.Show("Jump error: " + ex.Message); }
        }

        private void Restart()
        {
            try
            {
                _bird.Reset();
                _pipes.Reset();
                _score = 0; _started = false; _gameOver = false;
                _frame = 0; _panelY = -500f;
                _hasShield = false; _dayNightTimer = 0;

                try { sndMusic?.PlayLooping(); } catch { }

                _timer.Start();
            }
            catch (Exception ex) { MessageBox.Show("Restart error: " + ex.Message); }
        }

        private void UpdateGame(object sender, EventArgs e)
        {
            try
            {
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
                            sndPoint?.Play();
                        }
                        else if (!_pointPlaying)
                        {
                            _pointPlaying = true;
                            sndPoint?.Play();
                            Task.Run(async () => { await Task.Delay(300); _pointPlaying = false; });
                        }
                    }

                    Rectangle birdRect = new Rectangle(BirdX - BirdW / 2, (int)_bird.Y - BirdH / 2, BirdW, BirdH);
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
                                    sndPoint?.Play();
                                }
                            }
                            else if (obs.Type == ObstacleType.Shield)
                            {
                                var shieldRect = new Rectangle(obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                                if (birdRect.IntersectsWith(shieldRect))
                                {
                                    _hasShield = true;
                                    _pipes.RemoveObstacle(obs);
                                    sndPoint?.Play();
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
                                        sndPoint?.Play();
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
                    _bird.Reset();
                    _bird.Y = H / 2f + (float)Math.Sin(_frame * 0.05f) * 20f;
                }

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

        private void Die()
        {
            try
            {
                if (_gameOver) return;
                _gameOver = true;

                sndMusic?.Stop();
                sndHit?.Play();

                if (_score > _best) { _best = _score; File.WriteAllText("best.txt", _best.ToString()); }
                Task.Run(async () => { await Task.Delay(300); sndDie?.Play(); });
            }
            catch (Exception ex) { MessageBox.Show("Die error: " + ex.Message); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                if (imgBg != null)
                    g.DrawImage(imgBg, 0, 0, W, H);
                else
                    using (var b = new SolidBrush(_bgColor)) g.FillRectangle(b, 0, 0, W, H);

                if (imgGround != null)
                    g.DrawImage(imgGround, 0, H - GroundH, W, GroundH);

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
                        //if (imgCoin != null)
                        //    g.DrawImage(imgCoin, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                        //else if
                        //{
                        using (var b = new SolidBrush(Color.Gold))
                            g.FillEllipse(b, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                        using (var p = new Pen(Color.Orange, 3))
                            g.DrawEllipse(p, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                        //}
                    }
                    else if (obs.Type == ObstacleType.Shield)
                    {
                        //if (imgShield != null)
                        //{
                        //    g.DrawImage(imgShield, obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                        //}
                        //else 
                        //{
                        using (var b = new SolidBrush(Color.Cyan))
                            g.FillEllipse(b, obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                        using (var p = new Pen(Color.Blue, 3))
                            g.DrawEllipse(p, obs.Pos.X, obs.Pos.Y, PipeW, PipeW);
                        //}
                    }
                }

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

                g.DrawImage(imgBird, -BirdW / 2, -BirdH / 2, BirdW, BirdH);
                g.Restore(state);

                using (var f = new Font("Segoe UI", 50, FontStyle.Bold))
                {
                    string s = _score.ToString();
                    g.DrawString(s, f, Brushes.Black, W / 2 - g.MeasureString(s, f).Width / 2 + 3, 43);
                    g.DrawString(s, f, Brushes.White, W / 2 - g.MeasureString(s, f).Width / 2, 40);
                }

                if (!_started && !_gameOver)
                    DrawCenter(g, "Space / Click to Jump", new Font("Segoe UI", 24, FontStyle.Bold), H / 2 + 150, Color.White);

                if (_gameOver && _panelY > -200) DrawPanel(g);
            }
            catch (Exception ex) { MessageBox.Show("Paint error: " + ex.Message); }
        }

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