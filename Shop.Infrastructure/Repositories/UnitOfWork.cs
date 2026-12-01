using System.Collections.Concurrent;
using Shop.Domain.Common;
using Shop.Domain.Interfaces;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    private readonly ConcurrentDictionary<Type, object> _repos = new();
    private bool _disposed;

    public UnitOfWork(AppDbContext db) => _db = db;

    public IRepository<T> Repository<T>() where T : BaseEntity
        => (IRepository<T>)_repos.GetOrAdd(typeof(T), _ => new Repository<T>(_db));

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        await _db.DisposeAsync();
        _disposed = true;
    }
}