using lab1.Common;
using lab3.Infrastructure.Models;
using lab3.Infrastructure.Repositories;
using lab3.Infrastructure;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace lab1.ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var context = new Lab3Context();

            IRepository<BookModel> bookRepository =
                new EfRepository<BookModel>(context);

            var bookService =
                new CrudServiceAsync<BookModel>(bookRepository);

            // CREATE
            var book1 = new BookModel
            {
                Title = "1984",
                Author = "George Orwell",
                Year = 1949
            };

            var book2 = new BookModel
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Year = 2008
            };

            await bookService.CreateAsync(book1);
            await bookService.CreateAsync(book2);

            // READ ALL
            Console.WriteLine("Books in database:");
            var allBooks = await bookService.ReadAllAsync();
            foreach (var b in allBooks)
            {
                Console.WriteLine($"{b.Id}: {b.Title} ({b.Year})");
            }

            // PAGINATION
            Console.WriteLine("\nPagination (page 1, 1 item):");
            var page = await bookService.ReadAllAsync(1, 1);
            foreach (var b in page)
            {
                Console.WriteLine($"{b.Title}");
            }

            // UPDATE
            var firstBook = allBooks.First();
            firstBook.Year = 1950;
            await bookService.UpdateAsync(firstBook);

            // READ UPDATED
            Console.WriteLine("\nAfter update:");
            var updated = await bookService.ReadAllAsync();
            foreach (var b in updated)
            {
                Console.WriteLine($"{b.Title} ({b.Year})");
            }

            // DELETE
            await bookService.RemoveAsync(book2);

            // FINAL STATE
            Console.WriteLine("\nAfter delete:");
            var finalBooks = await bookService.ReadAllAsync();
            foreach (var b in finalBooks)
            {
                Console.WriteLine($"{b.Title}");
            }

            Console.WriteLine("\nDone. Press any key.");
            Console.ReadKey();
        }
    }
}