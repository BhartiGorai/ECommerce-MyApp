using ECommerce_MyApp.Infrastructure;
using ECommerce_MyApp.Domain.Entities;
using ECommerce_MyApp.Domain.DTOs;
using ECommerce_MyApp.Infrastructure.Database;
using ECommerce_MyApp.Application.Helpers;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_MyApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly EncryptionHelper _encryption;

        public AuthService(AppDbContext context, EncryptionHelper encryptionHelper)
        {
            _context = context;
            _encryption = encryptionHelper;
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var user = new Users
                {
                    USERNAME = request.Username,
                    EMAIL = request.Email,
                    GENDER = request.Gender,
                    PASSWORD = _encryption.Encrypt(request.Password),
                    ROLE = request.Role,
                    ISVERIFIED = 0
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return true;
            }
            
            catch (Exception ex)
            {
                throw new Exception("Register error: " + ex.Message);
            }
        }
    }
}
