using Auth.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Application.Dto;


namespace Auth.Infrastructure.Factories
{
    public abstract class UserFactory
    {
        public abstract Task<User> CreateUser(string userName, string firstName, string lastName, string middleName, string email, string password, string role);
        /*public abstract Task<UserDto> CreateUserForSendByEmail(string userName, string password, string role);*/
    }
}
