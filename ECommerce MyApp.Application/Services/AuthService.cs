using ECommerce_MyApp.Infrastructure;
using ECommerce_MyApp.Domain.Entities;
using ECommerce_MyApp.Domain.DTOs;
using ECommerce_MyApp.Infrastructure.Database;


namespace ECommerce_MyApp.Application.Services
{
    public class AuthService(AppDbContext context) : IAuthService
    {
        private readonly AppDbContext _context= context;

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            //var existingUser = _context.Users
            //     .FromSqlRaw(@"SELECT * FROM USERS WHERE EMAIL = :email AND ROWNUM = 1",
            //         new OracleParameter("email", request.Email))
            //     .AsEnumerable()
            //     .FirstOrDefault();

            //if (existingUser != null)
            //{
            //    return false;
            //}

            var user = new Users
            {
                USERNAME = request.Username,
                EMAIL = request.Email,
                GENDER = request.Gender,
                PASSWORD = request.Password,
                ROLE = request.Role,
                ISVERIFIED = 1
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    
}
