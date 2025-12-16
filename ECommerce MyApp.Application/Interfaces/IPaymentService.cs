using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce_MyApp.Application.Response;

namespace ECommerce_MyApp.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<APIResponse> GetTransactionsDetails();
    }
}
