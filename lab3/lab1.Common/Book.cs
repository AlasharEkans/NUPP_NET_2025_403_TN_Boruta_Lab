using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace lab1.Common
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Pages { get; set; }

        // Статичний генератор Random, потокобезпечний
        private static readonly ThreadLocal<Random> _rnd = new(() => new Random(Guid.NewGuid().GetHashCode()));
        private static int _counter = 0; // приклад для lock

        // Статичний метод CreateNew — генерує випадкову книгу
        public static Book CreateNew()
        {
            var r = _rnd.Value!;
            // приклад використання lock
            lock (typeof(Book))
            {
                _counter++;
            }

            return new Book
            {
                Id = Guid.NewGuid(),
                Title = $"Book {_counter}",
                Author = $"Author {r.Next(1, 500)}",
                Year = r.Next(1950, DateTime.Now.Year + 1),
                Pages = r.Next(50, 1200)
            };
        }

        public override string ToString() => $"{Title} by {Author} ({Year}) - {Pages}p";
    }
}
