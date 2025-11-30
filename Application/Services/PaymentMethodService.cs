using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domains.Entities;
using Domains.Interfaces;

namespace Application.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IRepository<PaymentMethod> _repository;
        private readonly IPaymentRepository _paymentRepository;
        public PaymentMethodService(IRepository<PaymentMethod> repository, IPaymentRepository paymentRepository)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
        }

        public async Task<bool> chkPaymentExistAsync(string paymentName)
        {
            return await _paymentRepository.ChkPaymentExist(paymentName);
        }

        public async Task<PaymentMethodDto> CreateAsync(PaymentMethodDto dto)
        {
            var paymentMethodObj = new PaymentMethod()
            {
                ModeOfPayment = dto.ModeOfPayment
            };
            await _repository.AddAsync(paymentMethodObj);
            dto.PaymentId = paymentMethodObj.PaymentId;
            return dto;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<PaymentMethodDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<PaymentMethodDto?> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(PaymentMethodDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
