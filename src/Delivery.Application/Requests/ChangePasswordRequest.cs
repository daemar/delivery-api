using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Requests
{
    public class ChangePasswordRequest
    {
        public string ID { get; set; } = string.Empty;
        public string newPassword { get; set; } = string.Empty;
    }
}
