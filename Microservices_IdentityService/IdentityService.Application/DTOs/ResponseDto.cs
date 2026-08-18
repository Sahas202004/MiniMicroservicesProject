using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.DTOs
{
    public class ResponseDto
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public object? Data { get; set; }
    }
}
