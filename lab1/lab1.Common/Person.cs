using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class Person
    {
        // Статичне поле
        public static int PeopleCount;

        // Статичний конструктор
        static Person()
        {
            PeopleCount = 0;
        }

        // Конструктор
        public Person(string name, int age)
        {
            Id = Guid.NewGuid();
            Name = name;
            Age = age;
            PeopleCount++;
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // Метод
        public virtual void Introduce()
        {
            Console.WriteLine($"Hello, my name is {Name} and I’m {Age} years old.");
        }
    }
}
