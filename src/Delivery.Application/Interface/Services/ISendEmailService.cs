using Delivery.Application.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface ISendEmailService
    {
        Task SendAsync(MailRequest request);
    }
}
