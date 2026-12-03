using System.Linq.Expressions;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Tests.Fakes;
public class TestRepository<T> : IRepository<T> where T : class, IEntity
{
    public List<T> Items { get; } = new();

    // includes are ignored: the in-memory list has no navigation loading
    public Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        => Task.FromResult(Items);

    public Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        => Task.FromResult(Items.FirstOrDefault(e => e.Id == id));

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes)
        => Task.FromResult(Items.Where(predicate.Compile()).ToList());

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