using CustomerService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerService.Application.Interfaces
{
    public interface ICustomerService
    {
        Task CreateCustomerAsync(CustomerRegisteredEvent customerEvent);
        Task UpdateCustomerAsync(string userId, UpdateCustomerRequest request);
    }
}
