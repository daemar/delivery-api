using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Responses
{
    public class ProductCategoryResponse
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        //public ICollection<ProductResponse> Product { get; set; } = new List<ProductResponse>();
    }
}
