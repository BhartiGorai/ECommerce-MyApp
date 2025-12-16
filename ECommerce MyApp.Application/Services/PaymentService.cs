
using ECommerce_MyApp.Application.Interfaces;
using ECommerce_MyApp.Application.Response;
using ECommerce_MyApp.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_MyApp.Application.Services
{
    public class PaymentService(AppDbContext context):IPaymentService
    {
        private readonly AppDbContext _context = context;
        public async Task<APIResponse> GetTransactionsDetails()
        {
            var getPaymentDetails = await _context.Users.ToListAsync();

            return new APIResponse
            {
                StatusCode = 200,
                Success = true,
                Message = "Transaction details fetched successfully",
                Data = getPaymentDetails
            };
        }
    }
}
