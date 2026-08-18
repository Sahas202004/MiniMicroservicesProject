using CustomerService.Application.DTOs;
using CustomerService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerService.Controllers
{
    [ApiController]
    [Route("aoi/[controller]")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService) {
            _customerService = customerService;
        }
        [Authorize]
        [HttpPut("update/{userId}")]
        public async Task<IActionResult> UpdateCustomer(
            string userId,
            [FromBody] UpdateCustomerRequest request)
        {
            try
            {
                await _customerService.UpdateCustomerAsync(userId, request);

                return Ok(new
                {
                    Message = "Customer updated successfully."
                });
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    Message = ex.Message
                });
            }
        }
    }
}
