using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IPaymentMethodService
    {
        Task<PaymentMethodDto?> GetAsync(int id);
        Task<List<PaymentMethodDto>> GetAllAsync();
        Task<PaymentMethodDto> CreateAsync(PaymentMethodDto dto);
        Task<bool> UpdateAsync(PaymentMethodDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> chkPaymentExistAsync(string paymentName);

    }
}
