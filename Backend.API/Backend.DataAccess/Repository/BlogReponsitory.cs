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
    public class BlogReponsitory : Reponsitory<Blog> , IBlogCategory
    {
        private DbContextApp _db;

        public BlogReponsitory(DbContextApp db) : base(db)
        {
            _db = db;
        }

        public void Update(Blog obj)
        {
            _db.Blogs.Update(obj);
        }
    }
}
