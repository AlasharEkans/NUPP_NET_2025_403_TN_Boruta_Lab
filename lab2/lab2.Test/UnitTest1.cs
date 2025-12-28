using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using lab1.Common;
using Xunit;

namespace lab1.Test
{
    public class CrudServiceAsyncTests : IDisposable
    {
        private readonly string _tempFile;
        public CrudServiceAsyncTests()
        {
            _tempFile = Path.Combine(Path.GetTempPath(), $"books_{Guid.NewGuid()}.json");
        }

        [Fact]
        public async Task CreateReadUpdateRemove_SaveLoad_Works()
        {
            var service = new CrudServiceAsync<Book>(_tempFile);

            var book = Book.CreateNew();
            var created = await service.CreateAsync(book);
            Assert.True(created);

            var read = await service.ReadAsync(book.Id);
            Assert.NotNull(read);

            read!.Pages += 10;
            var updated = await service.UpdateAsync(read);
            Assert.True(updated);

            var all = (await service.ReadAllAsync()).ToArray();
            Assert.Single(all);

            // Save
            var saved = await service.SaveAsync();
            Assert.True(saved);
            Assert.True(File.Exists(_tempFile));

            // Load into new service
            var service2 = new CrudServiceAsync<Book>(_tempFile);
            var loadResult = await service2.LoadAsync();
            Assert.True(loadResult);

            var loaded = (await service2.ReadAllAsync()).ToArray();
            Assert.Single(loaded);

            // Remove
            var removed = await service2.RemoveAsync(loaded[0]);
            Assert.True(removed);

            var afterRemove = (await service2.ReadAllAsync()).ToArray();
            Assert.Empty(afterRemove);
        }

        public void Dispose()
        {
            try { if (File.Exists(_tempFile)) File.Delete(_tempFile); } catch { }
        }
    }
}