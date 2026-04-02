using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class Payment
    {
        public Guid ID { get; set; }
        public Guid OrderID { get; set; }
        public string Method { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string TransactionID { get; set; }
        public int Status { get; set; }
    }
}
