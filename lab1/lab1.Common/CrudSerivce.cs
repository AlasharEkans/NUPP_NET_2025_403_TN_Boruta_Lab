using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class CrudService<T> : ICrudService<T> where T : class
    {
        private readonly List<T> _storage = new();

        public void Create(T element) => _storage.Add(element);

        public T Read(Guid id)
        {
            var prop = typeof(T).GetProperty("Id");
            return _storage.FirstOrDefault(x => (Guid)prop.GetValue(x)! == id)!;
        }

        public IEnumerable<T> ReadAll() => _storage;

        public void Update(T element)
        {
            var prop = typeof(T).GetProperty("Id");
            var id = (Guid)prop.GetValue(element)!;
            var existing = Read(id);
            if (existing != null)
            {
                _storage.Remove(existing);
                _storage.Add(element);
            }
        }

        public void Remove(T element) => _storage.Remove(element);
    }
}