using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Core
{
    /// <summary>
    /// Класс, отвечающий за отрисовку всех элементов игры.
    /// </summary>
    public class GameRenderer
    {
        private readonly AssetManager _assets;
        private readonly int _w;
        private readonly int _h;
        private readonly int _groundH;
        private readonly int _pipeW;
        private readonly int _birdW;
        private readonly int _birdH;
        private readonly int _birdX;

        private readonly Rectangle _btnRestart;
        private readonly Rectangle _btnMenu;

        /// <summary>
        /// Инициализирует рендерер с заданными размерами.
        /// </summary>
        public GameRenderer(AssetManager assets, int w, int h, int groundH, int pipeW, int birdW, int birdH, int birdX)
        {
            _assets = assets;
            _w = w;
            _h = h;
            _groundH = groundH;
            _pipeW = pipeW;
            _birdW = birdW;
            _birdH = birdH;
            _birdX = birdX;

            _btnRestart = new Rectangle(350, 580, 300, 70);
            _btnMenu = new Rectangle(350, 680, 300, 70);
        }

        /// <summary>
        /// Главный метод отрисовки кадра.
        /// </summary>
        public void Draw(Graphics g, Bird bird, PipeManager pipes, bool hasShield, bool started, bool gameOver, float panelY, int score, int best, bool isNight, Color fallbackBgColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            DrawBackground(g, isNight, fallbackBgColor);
            DrawGround(g);
            DrawObstacles(g, pipes);
            DrawBird(g, bird, hasShield);
            DrawScore(g, score);

            if (!started && !gameOver)
            {
                DrawCenterText(g, "Space / Click to Jump", new Font("Segoe UI", 24, FontStyle.Bold), _h / 2f + 150, Color.White);
            }

            if (gameOver && panelY > -200)
            {
                DrawGameOverPanel(g, score, best, panelY);
            }
        }

        /// <summary>
        /// Рисует фон (день или ночь).
        /// </summary>
        private void DrawBackground(Graphics g, bool isNight, Color fallback)
        {
            Image bg = isNight && _assets.ImgBgNight != null ? _assets.ImgBgNight : _assets.ImgBg;

            if (bg != null)
            {
                g.DrawImage(bg, 0, 0, _w, _h);
            }
            else
            {
                using (var b = new SolidBrush(fallback))
                {
                    g.FillRectangle(b, 0, 0, _w, _h);
                }
            }
        }

        /// <summary>
        /// Рисует землю.
        /// </summary>
        private void DrawGround(Graphics g)
        {
            if (_assets.ImgGround != null)
            {
                g.DrawImage(_assets.ImgGround, 0, _h - _groundH, _w, _groundH);
            }
        }

        /// <summary>
        /// Рисует трубы, монетки и щиты.
        /// </summary>
        private void DrawObstacles(Graphics g, PipeManager pipes)
        {
            foreach (var obs in pipes.Obstacles)
            {
                if (obs.Type == ObstacleType.Pipe)
                {
                    if (_assets.ImgPipeTop != null)
                    {
                        g.DrawImage(_assets.ImgPipeTop, obs.Pos.X, 0, _pipeW, obs.Pos.Y);
                    }
                    else
                    {
                        using (var b = new SolidBrush(Color.Green))
                        {
                            g.FillRectangle(b, obs.Pos.X, 0, _pipeW, obs.Pos.Y);
                        }
                    }

                    int bottomH = _h - _groundH - (obs.Pos.Y + pipes.PipeGap);

                    if (_assets.ImgPipeBot != null)
                    {
                        g.DrawImage(_assets.ImgPipeBot, obs.Pos.X, obs.Pos.Y + pipes.PipeGap, _pipeW, bottomH);
                    }
                    else
                    {
                        using (var b = new SolidBrush(Color.Green))
                        {
                            g.FillRectangle(b, obs.Pos.X, obs.Pos.Y + pipes.PipeGap, _pipeW, bottomH);
                        }
                    }
                }
                else if (obs.Type == ObstacleType.Coin)
                {
                    int coinSize = 100;
                    int offset = (_pipeW - coinSize) / 2;

                    using (var b = new SolidBrush(Color.Gold))
                    {
                        g.FillEllipse(b, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                    }

                    using (var p = new Pen(Color.Orange, 3))
                    {
                        g.DrawEllipse(p, obs.Pos.X + offset, obs.Pos.Y + offset, coinSize, coinSize);
                    }
                }
                else if (obs.Type == ObstacleType.Shield)
                {
                    using (var b = new SolidBrush(Color.Cyan))
                    {
                        g.FillEllipse(b, obs.Pos.X, obs.Pos.Y, _pipeW, _pipeW);
                    }

                    using (var p = new Pen(Color.Blue, 3))
                    {
                        g.DrawEllipse(p, obs.Pos.X, obs.Pos.Y, _pipeW, _pipeW);
                    }
                }
            }
        }

        /// <summary>
        /// Рисует птицу с учётом поворота и щита.
        /// </summary>
        private void DrawBird(Graphics g, Bird bird, bool hasShield)
        {
            var state = g.Save();

            g.TranslateTransform(_birdX, bird.Y);

            float angle = bird.Velocity * 4f;

            if (angle < -25f)
            {
                angle = -25f;
            }

            if (angle > 90f)
            {
                angle = 90f;
            }

            g.RotateTransform(angle);

            if (hasShield)
            {
                using (var b = new SolidBrush(Color.FromArgb(100, 0, 150, 255)))
                {
                    g.FillEllipse(b, -_birdW, -_birdH, _birdW * 2, _birdH * 2);
                }

                using (var p = new Pen(Color.Cyan, 2))
                {
                    g.DrawEllipse(p, -_birdW, -_birdH, _birdW * 2, _birdH * 2);
                }
            }

            if (_assets.ImgBird != null)
            {
                g.DrawImage(_assets.ImgBird, -_birdW / 2, -_birdH / 2, _birdW, _birdH);
            }

            g.Restore(state);
        }

        /// <summary>
        /// Рисует текущий счёт.
        /// </summary>
        private void DrawScore(Graphics g, int score)
        {
            using (var f = new Font("Segoe UI", 50, FontStyle.Bold))
            {
                string s = score.ToString();

                g.DrawString(s, f, Brushes.Black, _w / 2 - g.MeasureString(s, f).Width / 2 + 3, 43);
                g.DrawString(s, f, Brushes.White, _w / 2 - g.MeasureString(s, f).Width / 2, 40);
            }
        }

        /// <summary>
        /// Рисует панель Game Over.
        /// </summary>
        private void DrawGameOverPanel(Graphics g, int score, int best, float panelY)
        {
            int px = (_w - 600) / 2;
            int py = (int)panelY;
            int pw = 600;
            int ph = 600;

            using (var b = new SolidBrush(Color.FromArgb(222, 216, 149)))
            {
                g.FillRectangle(b, px, py, pw, ph);
            }

            using (var p = new Pen(Color.FromArgb(84, 56, 71), 8))
            {
                g.DrawRectangle(p, px, py, pw, ph);
            }

            DrawCenterText(g, "GAME OVER", new Font("Segoe UI", 44, FontStyle.Bold), py + 40, Color.Orange);
            DrawCenterText(g, "SCORE", new Font("Segoe UI", 24, FontStyle.Bold), py + 140, Color.Orange);
            DrawCenterText(g, score.ToString(), new Font("Segoe UI", 44, FontStyle.Bold), py + 180, Color.White);
            DrawCenterText(g, "BEST", new Font("Segoe UI", 24, FontStyle.Bold), py + 260, Color.Orange);
            DrawCenterText(g, best.ToString(), new Font("Segoe UI", 44, FontStyle.Bold), py + 300, Color.White);

            DrawButton(g, _btnRestart, "RESTART", Color.Orange);
            DrawButton(g, _btnMenu, "MENU", Color.FromArgb(240, 128, 128));
        }

        /// <summary>
        /// Рисует кнопку.
        /// </summary>
        private void DrawButton(Graphics g, Rectangle r, string text, Color bg)
        {
            using (var b = new SolidBrush(bg))
            {
                g.FillRectangle(b, r);
            }

            using (var p = new Pen(Color.FromArgb(84, 56, 71), 6))
            {
                g.DrawRectangle(p, r);
            }

            using (var f = new Font("Segoe UI", 24, FontStyle.Bold))
            {
                var sz = g.MeasureString(text, f);
                g.DrawString(text, f, Brushes.White, r.X + r.Width / 2 - sz.Width / 2, r.Y + r.Height / 2 - sz.Height / 2);
            }
        }

        /// <summary>
        /// Рисует текст по центру.
        /// </summary>
        private void DrawCenterText(Graphics g, string text, Font f, float y, Color c)
        {
            var sz = g.MeasureString(text, f);

            g.DrawString(text, f, Brushes.Black, _w / 2 - sz.Width / 2 + 4, y + 4);

            using (var b = new SolidBrush(c))
            {
                g.DrawString(text, f, b, _w / 2 - sz.Width / 2, y);
            }
        }

        /// <summary>
        /// Проверяет, попал ли клик в кнопку "RESTART".
        /// </summary>
        public bool IsRestartClicked(Point p)
        {
            return _btnRestart.Contains(p);
        }

        /// <summary>
        /// Проверяет, попал ли клик в кнопку "MENU".
        /// </summary>
        public bool IsMenuClicked(Point p)
        {
            return _btnMenu.Contains(p);
        }
    }
}