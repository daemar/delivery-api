using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class Client
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string ? Phone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
