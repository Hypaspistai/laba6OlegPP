using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6OlegPP
{
    internal class Point
    {
        public int X = 0;
        public int Y = 0;

        // Конструктор с параметрами
        public Point(int X, int Y)
        {
            this.X = X;
            this.Y = Y;
        }

        // Метод деконструкции (раскладывает объект на отдельные переменные)
        public void Deconstruct(out int x, out int y)
        {
            x = this.X;
            y = this.Y;
        }

        public string GetInfo()
        {
            return $"Точка с координатами: X = {X}, Y = {Y}";
        }
    }
}
