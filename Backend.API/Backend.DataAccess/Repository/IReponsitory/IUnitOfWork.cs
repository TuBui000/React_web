using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.DataAccess.Repository.IReponsitory
{
    public interface IUnitOfWork
    {
        ICategoryReponsitory Category {  get; }
        IBlogCategory Blog { get; }
        Task SaveAsync();
    }
}
