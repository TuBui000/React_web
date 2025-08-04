using Backend.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.DataAccess.Repository.IReponsitory
{
    public interface ICategoryReponsitory: IReponsitory<Category>
    {
        void Update(Category obj);
    }
}
