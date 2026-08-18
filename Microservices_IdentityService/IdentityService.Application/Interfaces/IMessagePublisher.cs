using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface IMessagePublisher
    {
        public Task PublishAsync<T>(T message);
    }
}
