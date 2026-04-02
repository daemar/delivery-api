using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface ITokenService
    {
        string GenerateJwtToken(User user,int time);
        string GenerateRefreshToken();
    }
}
