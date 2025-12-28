using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly ConcurrentDictionary<Guid, T> _storage = new();
        private readonly SemaphoreSlim _fileLock = new(1, 1); // для атомарного Save/Load
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        // конструктор: передай шлях до файлу (можна null) — тоді SaveAsync пропаде? ми вимагаємо шлях
        public CrudServiceAsync(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        }

        // --- допоміжне: отримати Id властивість і значення
        private static PropertyInfo GetIdProperty()
        {
            var prop = typeof(T).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            if (prop == null || prop.PropertyType != typeof(Guid))
                throw new InvalidOperationException("Type T must have a public Guid Id { get; set; } property.");
            return prop;
        }

        private static Guid GetId(T element)
        {
            var prop = GetIdProperty();
            var val = prop.GetValue(element);
            if (val == null) return Guid.Empty;
            return (Guid)val;
        }

        // --- CRUD

        public Task<bool> CreateAsync(T element)
        {
            var id = GetId(element);
            if (id == Guid.Empty)
                throw new InvalidOperationException("Element Id cannot be empty Guid.");

            var added = _storage.TryAdd(id, element);
            return Task.FromResult(added);
        }

        public Task<T?> ReadAsync(Guid id)
        {
            _storage.TryGetValue(id, out var item);
            return Task.FromResult(item);
        }

        public Task<IEnumerable<T>> ReadAllAsync()
        {
            // snapshot
            var list = _storage.Values.ToArray();
            return Task.FromResult<IEnumerable<T>>(list);
        }

        public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
            if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));

            var skip = (page - 1) * amount;
            var pageItems = _storage.Values.Skip(skip).Take(amount).ToArray();
            return Task.FromResult<IEnumerable<T>>(pageItems);
        }

        public Task<bool> UpdateAsync(T element)
        {
            var id = GetId(element);
            if (id == Guid.Empty) throw new InvalidOperationException("Element Id cannot be empty Guid.");

            var updated = false;
            _storage.AddOrUpdate(id,
                addValueFactory: (_) => { updated = true; return element; }, // if missing, will be added: updated=true
                updateValueFactory: (_, __) => { updated = true; return element; } // replaced
            );

            return Task.FromResult(updated);
        }

        public Task<bool> RemoveAsync(T element)
        {
            var id = GetId(element);
            var removed = _storage.TryRemove(id, out _);
            return Task.FromResult(removed);
        }

        // --- Save асинхронно (всього сховища) — потокобезпечно з fileLock
        public async Task<bool> SaveAsync()
        {
            await _fileLock.WaitAsync().ConfigureAwait(false);
            try
            {
                // серіалізуємо значення як масив
                var snapshot = _storage.Values.ToList();

                // гарантуємо директорию
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using var fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true);
                await JsonSerializer.SerializeAsync(fs, snapshot, _jsonOptions).ConfigureAwait(false);
                await fs.FlushAsync().ConfigureAwait(false);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        // --- додатковий: LoadFromFile (синхронно/асинхронно) — приватний, викликати при потребі
        public async Task<bool> LoadAsync()
        {
            if (!File.Exists(_filePath)) return false;

            await _fileLock.WaitAsync().ConfigureAwait(false);
            try
            {
                using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
                var list = await JsonSerializer.DeserializeAsync<List<T>>(fs, _jsonOptions).ConfigureAwait(false);
                if (list != null)
                {
                    _storage.Clear();
                    foreach (var item in list)
                    {
                        var id = GetId(item);
                        if (id == Guid.Empty) continue;
                        _storage.TryAdd(id, item);
                    }
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        // --- IEnumerable impl (snapshot to avoid collection-modified issues)
        public IEnumerator<T> GetEnumerator()
        {
            return _storage.Values.ToList().GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}