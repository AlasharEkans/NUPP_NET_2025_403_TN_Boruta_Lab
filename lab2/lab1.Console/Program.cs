using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using lab1.Common;

namespace lab1.ConsoleApp
{
    internal class Program
    {
        private static readonly object _consoleLock = new();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Start parallel creation demo...");

            var filePath = Path.Combine(Environment.CurrentDirectory, "output", "books_async.json");
            var service = new CrudServiceAsync<Book>(filePath);

            int totalToCreate = 10_000; 
            int concurrency = Environment.ProcessorCount; 

            var sw = Stopwatch.StartNew();

            // SemaphoreSlim: обмежуємо одночасні паралельні операції (не обов'язково потрібне при використанні ConcurrentDictionary)
            var sem = new SemaphoreSlim(concurrency);

            
            var doneEvent = new AutoResetEvent(false);
            int completed = 0;

            
            var ids = new ConcurrentBag<Guid>();

            // Паралельна генерація: використовуємо Parallel.For, але викликаємо синхронну блокуючу CreateAsync (GetAwaiter().GetResult)
            Parallel.For(0, totalToCreate, new ParallelOptions { MaxDegreeOfParallelism = concurrency }, i =>
            {
                sem.Wait(); // обмежуємо concurency
                try
                {
                    var book = Book.CreateNew();

                    // CreateAsync повертає Task<bool> — блокуємо тут (Parallel не підтримує await)
                    var created = service.CreateAsync(book).GetAwaiter().GetResult();
                    if (created) ids.Add(book.Id);

                    
                    lock (_consoleLock)
                    {
                        if (i % 2000 == 0) 
                            Console.WriteLine($"Created {i} items so far...");
                    }

                    // оновлюємо лічильник і сигналимо при завершенні
                    Interlocked.Increment(ref completed);
                    if (completed == totalToCreate) doneEvent.Set();
                }
                finally
                {
                    sem.Release();
                }
            });

            
            doneEvent.WaitOne();

            sw.Stop();
            Console.WriteLine($"Parallel creation finished in {sw.ElapsedMilliseconds} ms. Created items: {ids.Count}");

            // Статистика (min/max/avg) по Pages та Year
            var all = (await service.ReadAllAsync()).ToArray();
            if (all.Length > 0)
            {
                var pages = all.Select(b => b.Pages);
                var years = all.Select(b => b.Year);

                Console.WriteLine($"Pages -> Min: {pages.Min()}, Max: {pages.Max()}, Avg: {pages.Average():F2}");
                Console.WriteLine($"Year  -> Min: {years.Min()}, Max: {years.Max()}, Avg: {years.Average():F2}");
            }

            // Збереження асинхронно у файл
            Console.WriteLine("Saving to file asynchronously...");
            var saveResult = await service.SaveAsync();
            Console.WriteLine(saveResult ? "Saved successfully." : "Save failed.");

            // одночасний приклад: запустимо кілька паралельних SaveAsync щоб показати SemaphoreSlim у сервісі (він блокує запис)
            var saveTasks = Enumerable.Range(0, 4).Select(_ => Task.Run(async () =>
            {
                var ok = await service.SaveAsync();
                lock (_consoleLock) Console.WriteLine($"Concurrent save result: {ok}");
            })).ToArray();

            await Task.WhenAll(saveTasks);

            Console.WriteLine("Demo finished.");
        }
    }
}