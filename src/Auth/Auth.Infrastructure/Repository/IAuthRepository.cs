using Auth.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Infrastructure.Repository
{
    public interface IAuthRepository
    {
        Task<bool> CreateUserAsync(User user);
    }
}
