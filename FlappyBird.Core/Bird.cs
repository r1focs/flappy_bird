using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlappyBird.Core
{
    /// <summary>
    /// Класс, описывающий игрового персонажа (птицу) и его физику.
    /// </summary>
    public class Bird
    {
        public float Y;

        public float Velocity;

        public float Gravity = 1f; 

        public float JumpForce = -12f;

        public int X = 100;

        public int Width = 40;

        public int Height = 30;

        public float StartY;

        /// <summary>
        /// Инициализирует птицу на заданной высоте.
        /// </summary>
        /// <param name="startY">Начальная координата Y.</param>
        public Bird(float startY)
        {
            try
            {
                StartY = startY;
                Y = startY;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Bird init error: " + ex.Message);
            }
        }

        /// <summary>
        /// Обновляет положение птицы под действием гравитации. 
        /// </summary>
        public void Update()
        {
            try
            {
                Velocity += Gravity;
                Y += Velocity;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Bird update error: " + ex.Message); 
            }
        }

        /// <summary>
        /// Совершает прыжок (импульс вверх).
        /// </summary>
        public void Jump() 
        {
            try
            {
                Velocity = JumpForce;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Bird jump error: " + ex.Message);
            }
        }

        /// <summary>
        /// Сбрасывает птицу в начальное положение.
        /// </summary>
        public void Reset()
        {
            try
            {
                Y = StartY;
                Velocity = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Bird reset error: " + ex.Message);
            }
        }
    }
}
