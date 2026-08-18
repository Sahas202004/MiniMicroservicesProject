using CustomerService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerService.Application.Interfaces
{
    public interface IRepository
    {
        Task AddAsync(Customer customer);

        Task<Customer?> GetByUserIdAsync(string userId);

        Task<bool> ExistsByUserIdAsync(string userId);

        Task SaveChangesAsync();
    }
}
