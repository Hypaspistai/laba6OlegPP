using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6OlegPP
{
    internal class Triangle
    {
        public double a;
        public double b;
        public double c;

        public Triangle(double a, double b, double c)
        {
            // this.a - поле класса, a - параметр конструктора
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Правило: сумма любых двух сторон должна быть больше третьей
        public bool IsValid()
        {
            // Проверка условий:
            // 1. a + b > c
            // 2. a + c > b
            // 3. b + c > a
            if (a + b > c && a + c > b && b + c > a)
            {
                return true; // Треугольник существует
            }
            else
            {
                return false; // Треугольник НЕ существует
            }

            // Короткая запись:
            // return (a + b > c && a + c > b && b + c > a);
        }

        public string PrintSides()
        {
            return $"Стороны треугольника: a = {a}, b = {b}, c = {c}";
        }
    }
}
