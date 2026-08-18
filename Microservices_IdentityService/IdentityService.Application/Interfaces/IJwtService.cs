using IdentityService.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface IJwtService
    {
        public string GetJwtToken(ApplicationUser user);
    }
}
