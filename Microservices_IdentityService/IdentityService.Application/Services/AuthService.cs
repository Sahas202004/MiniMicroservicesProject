using IdentityService.Application.DTOs;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entity;
using IdentityService.Infrastructure.Events;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IJwtService _jwtService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMessagePublisher _publisher;

        public AuthService(
            IJwtService jwtService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMessagePublisher publisher)
        {
            _jwtService = jwtService;
            _userManager = userManager;
            _signInManager = signInManager;
            _publisher = publisher;
        }

        public async Task<ResponseDto> RegisterAsync(RegisterUserDto registerDto)
        {
            var existingEmail = await _userManager.FindByEmailAsync(registerDto.Email);

            if (existingEmail != null)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "User already exists with this email."
                };
            }

            var existingUserName = await _userManager.FindByNameAsync(registerDto.UserName);

            if (existingUserName != null)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Username already exists."
                };
            }

            var user = new ApplicationUser
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = string.Join(", ", result.Errors.Select(x => x.Description))
                };
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            var userRegisteredEvent = new UserRegisteredEvent
            {
                UserId = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber!,
                FirstName=registerDto.FirstName!,
                LastName=registerDto.LastName!,
            };
            await _publisher.PublishAsync(userRegisteredEvent);

            if (!roleResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = string.Join(", ", roleResult.Errors.Select(x => x.Description))
                };
            }

            return new ResponseDto
            {
                IsSuccess = true,
                Message = "Registration successful."
            };
        }

        public async Task<ResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password."
                };
            }

            var signInResult = await _signInManager.CheckPasswordSignInAsync(
                user,
                loginDto.Password,
                false);

            if (!signInResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password."
                };
            }

            var token = _jwtService.GetJwtToken(user);

            var loginResponse = new LoginResponseDto
            {
                UserId = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                Token = token
            };

            return new ResponseDto
            {
                IsSuccess = true,
                Message = "Login successful.",
                Data = loginResponse
            };
        }
    }
}