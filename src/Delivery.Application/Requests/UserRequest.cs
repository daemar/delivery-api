using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Requests
{
    public class UserRequest
    {
        public string ID { get; set; }=string.Empty;
        public string UserName { get; set; }=string.Empty;
        public string Password { get; set; } = string.Empty;
        public int RolID { get; set; }
    }
}
