
using ECommerce_MyApp.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce_MyApp.Infrastructure
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequest request);
        string LoginAsync(LoginRequest request);
    }
}
