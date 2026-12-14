using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Lab1.Models;

namespace Lab1.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
{
    private readonly List<T> _collection = new List<T>();
    private readonly string _filePath;
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public CrudServiceAsync(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<bool> CreateAsync(T element)
    {
        await _semaphore.WaitAsync();
        try
        {
            _collection.Add(element);
            return true;
        }
        finally { _semaphore.Release(); }
    }

    public async Task<T?> ReadAsync(Guid id)
    {
        await _semaphore.WaitAsync();
        try
        {
            return _collection.FirstOrDefault(e => e.Id == id);
        }
        finally { _semaphore.Release(); }
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return _collection.ToList();
        }
        finally { _semaphore.Release(); }
    }

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        await _semaphore.WaitAsync();
        try
        {
            return _collection.Skip((page - 1) * amount).Take(amount).ToList();
        }
        finally { _semaphore.Release(); }
    }

    public async Task<bool> UpdateAsync(T element)
    {
        await _semaphore.WaitAsync();
        try
        {
            var index = _collection.FindIndex(e => e.Id == element.Id);
            if (index == -1) return false;

            _collection[index] = element;
            return true;
        }
        finally { _semaphore.Release(); }
    }

    public async Task<bool> RemoveAsync(T element)
    {
        await _semaphore.WaitAsync();
        try
        {
            var item = _collection.FirstOrDefault(e => e.Id == element.Id);
            if (item != null) return _collection.Remove(item);
            return false;
        }
        finally { _semaphore.Release(); }
    }

    public async Task<bool> SaveAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            var json = JsonSerializer.Serialize(_collection, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
            return true;
        }
        catch { return false; }
        finally { _semaphore.Release(); }
    }

    public IEnumerator<T> GetEnumerator() => _collection.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}