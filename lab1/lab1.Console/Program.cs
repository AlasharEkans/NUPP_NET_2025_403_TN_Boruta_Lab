using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab1.Common;
using System;

namespace lab1.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bookService = new CrudService<Book>();

            var book1 = new Book("1984", "George Orwell", 1949);
            var book2 = new Book("Clean Code", "Robert C. Martin", 2008);
            var book3 = new Book("Lord of the Rings", "John R. R. Tolkien", 1954);
            var book4 = new Book("House with Good Bones", "T. Kingfisher", 2024);

            bookService.Create(book1);
            bookService.Create(book2);
            bookService.Create(book3);
            bookService.Create(book4);

            var librarian = new Librarian("Anna", 35, "EMP123", "Literature");
            librarian.OnBookAdded += (book) => System.Console.WriteLine($"Event: '{book.Title}' was added!");

            librarian.AddBook(book1);

            System.Console.WriteLine("\nAll books:");
            foreach (var book in bookService.ReadAll())
            {
                System.Console.WriteLine($"- {book.GetShortInfo()}");
            }

            System.Console.WriteLine($"\nIs '{book1.Title}' classic? {Book.IsClassic(book1)}");
            System.Console.WriteLine($"\nIs '{book4.Title}' classic? {Book.IsClassic(book4)}");
        }
    }
}