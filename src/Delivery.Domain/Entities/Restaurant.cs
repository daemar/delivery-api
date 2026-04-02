using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class Restaurant
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Schedule { get; set; }
        public bool IsOpen { get; set; }
    }
}
