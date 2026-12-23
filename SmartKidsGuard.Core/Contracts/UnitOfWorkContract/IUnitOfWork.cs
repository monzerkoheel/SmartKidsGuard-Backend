using SmartKidsGuard.Core.Contracts.RepositoriesContract;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.UnitOfWorkContract
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<T> Repository<T>() where T : BaseModel;
        Task<int> CompleteAsync();
    }
}
