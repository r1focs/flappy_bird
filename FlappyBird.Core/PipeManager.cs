using System;
using System.Collections.Generic;
using System.Drawing;

namespace FlappyBird.Core
{
    /// <summary>Тип препятствия или лута.</summary>
    public enum ObstacleType
    {
        /// <summary>Труба (препятствие).</summary>
        Pipe,

        /// <summary>Монетка (бонус).</summary>
        Coin,

        /// <summary>Щит (защита).</summary>
        Shield
    }

    /// <summary>Класс препятствия.</summary>
    public class Obstacle
    {
        /// <summary>Позиция препятствия (X, Y).</summary>
        public Point Pos;

        /// <summary>Тип препятствия.</summary>
        public ObstacleType Type;

        /// <summary>Флаг, было ли начислено очко.</summary>
        public bool IsScored;
    }

    /// <summary>
    /// Менеджер препятствий и лута (трубы, монетки, щиты).
    /// </summary>
    public class PipeManager
    {
        /// <summary>Ширина трубы.</summary>
        public int PipeWidth = 60;

        /// <summary>Расстояние между трубами.</summary>
        public int PipeGap = 150;

        /// <summary>Скорость движения.</summary>
        public int PipeSpeed = 3;

        /// <summary>Интервал появления (в кадрах).</summary>
        public int SpawnInterval = 90;

        /// <summary>Высота мира.</summary>
        public int WorldHeight;

        /// <summary>Высота земли.</summary>
        public int GroundHeight;

        private List<Obstacle> _obstacles = new List<Obstacle>();
        private int _spawnTimer;
        private Random _rnd = new Random();

        /// <summary>Список активных объектов на экране.</summary>
        public List<Obstacle> Obstacles => _obstacles;

        /// <summary>
        /// Инициализирует менеджер препятствий.
        /// </summary>
        /// <param name="worldHeight">Высота мира.</param>
        /// <param name="groundHeight">Высота земли.</param>
        public PipeManager(int worldHeight, int groundHeight)
        {
            try
            {
                WorldHeight = worldHeight;
                GroundHeight = groundHeight;
            }
            catch (Exception ex)
            {
                Console.WriteLine("PipeManager init error: " + ex.Message);
            }
        }

        /// <summary>
        /// Создает новое препятствие или лут (трубу, монетку или щит).
        /// </summary>
        private void CreateObstacle()
        {
            try
            {
                int chance = _rnd.Next(100);

                if (chance < 15) // 15% шанс на монетку
                {
                    int randomY = _rnd.Next(100, WorldHeight - GroundHeight - 100);
                    _obstacles.Add(new Obstacle
                    {
                        Pos = new Point(WorldHeight, randomY),
                        Type = ObstacleType.Coin
                    });
                }
                else if (chance < 25) // 10% шанс на щит (защиту)
                {
                    int randomY = _rnd.Next(100, WorldHeight - GroundHeight - 100);
                    _obstacles.Add(new Obstacle
                    {
                        Pos = new Point(WorldHeight, randomY),
                        Type = ObstacleType.Shield
                    });
                }
                else // 75% шанс на обычную трубу
                {
                    int minTop = 80;
                    int maxTop = WorldHeight - GroundHeight - PipeGap - 80;
                    int randomY = _rnd.Next(minTop, maxTop);

                    _obstacles.Add(new Obstacle
                    {
                        Pos = new Point(WorldHeight, randomY),
                        Type = ObstacleType.Pipe
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("CreateObstacle error: " + ex.Message);
            }
        }

        /// <summary>
        /// Обновляет препятствия. Возвращает количество начисленных очков.
        /// </summary>
        /// <param name="birdX">Координата X птицы для начисления очков.</param>
        /// <returns>Количество очков.</returns>
        public int Update(int birdX)
        {
            int gained = 0;

            try
            {
                _spawnTimer++;

                if (_spawnTimer >= SpawnInterval)
                {
                    _spawnTimer = 0;
                    CreateObstacle();
                }

                for (int i = _obstacles.Count - 1; i >= 0; i--)
                {
                    var obs = _obstacles[i];
                    obs.Pos = new Point(obs.Pos.X - PipeSpeed, obs.Pos.Y);

                    if (!obs.IsScored && obs.Pos.X + PipeWidth < birdX)
                    {
                        obs.IsScored = true;

                        if (obs.Type == ObstacleType.Pipe)
                        {
                            gained += 1;
                        }

                        if (obs.Type == ObstacleType.Coin)
                        {
                            gained += 5;
                        }
                    }

                    if (obs.Pos.X + PipeWidth < -20)
                    {
                        _obstacles.RemoveAt(i);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("PipeManager update error: " + ex.Message);
            }

            return gained;
        }

        /// <summary>
        /// Удаляет препятствие из списка (например, при столкновении).
        /// </summary>
        /// <param name="obs">Объект препятствия.</param>
        public void RemoveObstacle(Obstacle obs)
        {
            try
            {
                _obstacles.Remove(obs);
            }
            catch (Exception ex)
            {
                Console.WriteLine("RemoveObstacle error: " + ex.Message);
            }
        }

        /// <summary>
        /// Очищает все препятствия и сбрасывает таймер.
        /// </summary>
        public void Reset()
        {
            try
            {
                _obstacles.Clear();
                _spawnTimer = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("PipeManager reset error: " + ex.Message);
            }
        }
    }
}