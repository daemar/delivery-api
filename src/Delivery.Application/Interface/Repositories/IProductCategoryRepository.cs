using Delivery.Application.Interfaces.Repositories;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Repositories
{
    public interface IProductCategoryRepository:IRepository<ProductCategory>
    {
    }
}
