using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        // Метод
        public void DisplayInfo()
        {
            Console.WriteLine($"{Title} by {Author}, {Year}");
        }

        // Статичний метод
        public static bool IsClassic(Book book)
        {
            return DateTime.Now.Year - book.Year > 50;
        }
    }
}
