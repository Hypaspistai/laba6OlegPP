using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6OlegPP
{
    internal class Student
    {
        public string name;
        public int age;

        // 1. Конструктор без параметров (имя "Иван", возраст 18)
        public Student() : this("Иван", 18)  // вызывает третий конструктор
        {
            // this("Иван", 18) вызывает конструктор с двумя параметрами и передаёт туда "Иван" и 18
        }

        // 2. Конструктор с одним параметром (только имя - имя, 18)
        public Student(string name) : this(name, 18)  // вызывает третий конструктор
        {
            // this(name, 18) вызывает конструктор с двумя параметрами и передаёт туда полученное имя и возраст 18
        }

        // 3. Конструктор с двумя параметрами (имя и возраст)
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string PrintInfo()
        {
            return $"Студент: {name}, Возраст: {age}";
        }
    }
}
