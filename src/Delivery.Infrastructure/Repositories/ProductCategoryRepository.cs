using Delivery.Application.Interface.Repositories;
using Delivery.Domain.Entities;
using Delivery.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Infrastructure.Repositories
{
    public class ProductCategoryRepository(ApplicationDbContext context):Repository<ProductCategory>(context),IProductCategoryRepository
    {
    }
}
