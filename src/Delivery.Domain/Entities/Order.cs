using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Domain.Entities
{
    public class Order
    {
        public Guid ID { get; set; }
        public string ClientID { get; set; }
        public string RestaurantID { get; set; }
        public string DeliveryDriverID { get; set; }
        public DateTime DateTime { get; set; }
        public int Status { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Subtotal { get; set; }
        public string DeliveryAddress { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
