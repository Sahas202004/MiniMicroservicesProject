using CustomerService.Application.DTOs;
using CustomerService.Application.Interfaces;
using CustomerService.Domain.Entities;

namespace CustomerService.Application.Services
{
    public class CustomerServices : ICustomerService
    {
        private readonly IRepository _repo;

        public CustomerServices(IRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateCustomerAsync(CustomerRegisteredEvent customerEvent)
        {
            //throw new Exception("Database is down");

            var exists = await _repo.ExistsByUserIdAsync(customerEvent.UserId);

            if (exists)
            {
                return;
            }

            var customer = new Customer
            {
                CustomerId = Guid.NewGuid(),
                UserId = customerEvent.UserId,
                FirstName = customerEvent.FirstName,
                LastName = customerEvent.LastName,
                PhoneNumber = customerEvent.PhoneNumber
            };

            await _repo.AddAsync(customer);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateCustomerAsync(string userId, UpdateCustomerRequest request)
        {
            var customer = await _repo.GetByUserIdAsync(userId);

            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.PhoneNumber = request.PhoneNumber;
            customer.Address = request.Address;

            await _repo.SaveChangesAsync();
        }
    }
}