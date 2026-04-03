using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DeviceRepair.Common
{
    public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
    {
        // Thread-safe колекція
        private readonly ConcurrentDictionary<Guid, T> _items = new();
        
        // Світлофор для безпечного запису у файл
        private readonly SemaphoreSlim _fileSemaphore = new(1, 1);

        public Task<bool> CreateAsync(T element)
        {
            return Task.FromResult(_items.TryAdd(element.Id, element));
        }

        public Task<T> ReadAsync(Guid id)
        {
            _items.TryGetValue(id, out var element);
            return Task.FromResult(element);
        }

        public Task<IEnumerable<T>> ReadAllAsync()
        {
            return Task.FromResult(_items.Values.AsEnumerable());
        }

        // Пагінація за допомогою LINQ
        public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            var pagedData = _items.Values
                .Skip((page - 1) * amount)
                .Take(amount);
            return Task.FromResult(pagedData);
        }

        public Task<bool> UpdateAsync(T element)
        {
            if (_items.ContainsKey(element.Id))
            {
                _items[element.Id] = element;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> RemoveAsync(T element)
        {
            return Task.FromResult(_items.TryRemove(element.Id, out _));
        }

        // Асинхронне та потокобезпечне збереження
        public async Task<bool> SaveAsync(string filePath)
        {
            await _fileSemaphore.WaitAsync();
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
                await JsonSerializer.SerializeAsync(stream, _items.Values, options);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                _fileSemaphore.Release();
            }
        }

        public IEnumerator<T> GetEnumerator() => _items.Values.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}