using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Tests.Fakes;
public class TestRepository<T> : IRepository<T> where T : class, IEntity
{
    public List<T> Items { get; } = new();

    public async Task<List<T>> GetAllAsync() => Items;
    public async Task<T?> GetByIdAsync(int id) => Items.FirstOrDefault(e => e.Id == id);

    public void Add(T entity) => Items.Add(entity);
     public void Update(T entity)
    {
        var existingEntity = Items.FirstOrDefault(e => e.Id == entity.Id);
        if (existingEntity != null)
        {
            var index = Items.IndexOf(existingEntity);
            Items[index] = entity;
        }
    }

    public void Delete(T entity) => Items.Remove(entity);
    public Task<int> SaveChangesAsync() => Task.FromResult(1);
}