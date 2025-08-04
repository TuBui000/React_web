using Backend.DataAccess.Data;
using Backend.DataAccess.Repository.IReponsitory;
using Backend.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.DataAccess.Repository
{
    public class CategoryReponsitory : Reponsitory<Category>, ICategoryReponsitory
    {
        private readonly DbContextApp _db;
        public CategoryReponsitory(DbContextApp db) : base(db)
        {
            _db = db;
        }

        public void Update(Category obj)
        {
             _db.Categories.Update(obj);
        }   
    }
}
