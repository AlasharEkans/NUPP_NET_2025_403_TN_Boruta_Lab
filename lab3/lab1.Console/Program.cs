using lab1.Common;
using lab3.NoSql;
using lab3.NoSql.Models;
using lab3.NoSql.Repositories;
using MongoDB.Bson;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace lab1.ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IRepository<BookDocument> bookRepository =
                new MongoRepository<BookDocument>("Books");

            // CREATE
            var book1 = new BookDocument
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Year = 2008,
                Pages = 464
            };

            var book2 = new BookDocument
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                Year = 1999,
                Pages = 352
            };

            await bookRepository.AddAsync(book1);
            await bookRepository.AddAsync(book2);

            // READ ALL
            Console.WriteLine("Books in MongoDB:");
            var allBooks = (await bookRepository.GetAllAsync()).ToList();
            foreach (var b in allBooks)
            {
                Console.WriteLine($"{b.Id} | {b.Title} | {b.Author}");
            }

            // UPDATE
            var firstBook = allBooks.First();
            firstBook.Pages += 10;
            await bookRepository.Update(firstBook);

            Console.WriteLine("\nAfter update:");
            var updatedBooks = await bookRepository.GetAllAsync();
            foreach (var b in updatedBooks)
            {
                Console.WriteLine($"{b.Title} - Pages: {b.Pages}");
            }

            // DELETE
            var bookToDelete = allBooks.Last();
            await bookRepository.Delete(bookToDelete.Id!);

            Console.WriteLine("\nAfter delete:");
            var finalBooks = await bookRepository.GetAllAsync();
            foreach (var b in finalBooks)
            {
                Console.WriteLine($"{b.Title}");
            }

            Console.WriteLine("\nDone. Press any key.");
            Console.ReadKey();
        }
    }
}