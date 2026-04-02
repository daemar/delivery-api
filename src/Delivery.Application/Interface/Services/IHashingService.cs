using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IHashingService
    {
        bool ValidatePassword(string password, string correctHash, string salt);
        string CreateHash(string password, out string salt);
    }
}
