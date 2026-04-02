using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class DeliveryDriver
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Vehicle { get; set; }
        public string Phone { get; set; }
        public bool Status { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
