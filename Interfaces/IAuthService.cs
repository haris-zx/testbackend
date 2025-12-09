
using future.Dto;
using future.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace crudOperation.Interface
{
    public interface IAuthService
    {

        public User AddUser(future.Dto.UserDto user);

        public object  LoginRequest(LoginRequestDto login);

       public object  Refresh(string refreshToken);
        public string GenerateRefreshToken();
    }
}
