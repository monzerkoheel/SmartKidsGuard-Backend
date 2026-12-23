using SmartKidsGuard.Core.Contracts.RepositoriesContract;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Repository.Data;
using SmartKidsGuard.Repository.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Repository.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private Hashtable _repositories;
        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
        }
        public async Task<int> CompleteAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _dbContext.DisposeAsync();
        }

        public IGenericRepository<T> Repository<T>() where T : BaseModel
        {
            var Key = typeof(T).Name;
            if (!_repositories.ContainsKey(Key))
            {
                var repo = new GenericRepository<T>(_dbContext);
                _repositories.Add(Key, repo);
            }
            return _repositories[Key] as IGenericRepository<T>;
        }
    }
}
