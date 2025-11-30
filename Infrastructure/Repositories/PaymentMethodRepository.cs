using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domains.Entities;
using Domains.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PaymentMethodRepository : IRepository<PaymentMethod>,IPaymentRepository
    {
        private readonly AppDbContext _db;
        public PaymentMethodRepository(AppDbContext db) 
        {
            _db = db;
        }

        public async Task AddAsync(PaymentMethod entity)
        {
            await _db.PaymentMethods.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ChkPaymentExist(string paymentName)
        {
            IQueryable<PaymentMethod> query = _db.PaymentMethods;
            return await query.AnyAsync(c => c.ModeOfPayment == paymentName);
        }

        public Task DeleteAsync(PaymentMethod entity)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentMethod> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PaymentMethod>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(PaymentMethod entity)
        {
            throw new NotImplementedException();
        }
    }
}
