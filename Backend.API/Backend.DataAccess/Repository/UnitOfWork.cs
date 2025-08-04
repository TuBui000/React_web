using Backend.DataAccess.Data;
using Backend.DataAccess.Repository.IReponsitory;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.DataAccess.Repository
{
    public class UnitOfWork: IUnitOfWork
    {
        private DbContextApp _db;
        public ICategoryReponsitory Category { get; private set; }
        public IBlogCategory Blog {  get; private set; }
        public UnitOfWork(DbContextApp db)
        {
            _db = db;
            Category = new CategoryReponsitory(_db);
            Blog = new BlogReponsitory(_db);
        }
        public async Task SaveAsync() 
        {
           await _db.SaveChangesAsync();
        }
    }
}
