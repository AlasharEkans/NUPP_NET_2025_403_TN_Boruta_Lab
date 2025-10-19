using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace lab1.Common
{
    public class CrudService<T> : ICrudService<T> where T : class
    {
        private readonly List<T> _storage = new();

        public void Create(T element) => _storage.Add(element);

        public T Read(Guid id)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) throw new InvalidOperationException("Type T must have a property 'Id' of type Guid.");
            return _storage.FirstOrDefault(x => (Guid)prop.GetValue(x)! == id)!;
        }

        public IEnumerable<T> ReadAll() => _storage;

        public void Update(T element)
        {
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) throw new InvalidOperationException("Type T must have a property 'Id' of type Guid.");
            var id = (Guid)prop.GetValue(element)!;
            var existing = Read(id);
            if (existing != null)
            {
                _storage.Remove(existing);
                _storage.Add(element);
            }
        }

        public void Remove(T element) => _storage.Remove(element);

        // 🆕 Метод збереження у файл
        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_storage, options);
            File.WriteAllText(filePath, json);
            Console.WriteLine($"Data saved to {filePath}");
        }

        // 🆕 Метод завантаження з файлу
        public void Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            string json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<List<T>>(json);

            if (data != null)
            {
                _storage.Clear();
                _storage.AddRange(data);
                Console.WriteLine($"Loaded {_storage.Count} items from {filePath}");
            }
        }
    }
}