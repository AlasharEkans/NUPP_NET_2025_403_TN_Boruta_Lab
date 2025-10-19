using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab1.Common;
using System.IO;
using System.Text.Json;
using System;

namespace lab1.ConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            var bookService = new CrudService<Book>();

            // Додаємо кілька книг
            var book1 = new Book("1984", "George Orwell", 1949);
            var book2 = new Book("The Devils", "Joe Abercrombie", 2025);
            bookService.Create(book1);
            bookService.Create(book2);

            // Зберігаємо в JSON
            string filePath = "books.json";
            bookService.Save(filePath);

            // Створюємо новий сервіс і завантажуємо з файлу
            var loadedBookService = new CrudService<Book>();
            loadedBookService.Load(filePath);

            Console.WriteLine("\nBooks loaded from file:");
            foreach (var b in loadedBookService.ReadAll())
            {
                Console.WriteLine($"- {b.Title} by {b.Author} ({b.Year})");
            }

            Console.WriteLine($"\nIs '{book1.Title}' classic? {Book.IsClassic(book1)}");

            Console.WriteLine($"\nIs '{book2.Title}' classic? {Book.IsClassic(book2)}");
        }
    }
}