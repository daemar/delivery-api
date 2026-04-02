using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class Card
    {
        public int ID { get; set; }
        public String ClientID { get; set; }
        public String Number { get; set; }
        public String Name { get; set; }
        public String ExperationDate { get; set; }
        public String CVV { get; set; }
    }
}
