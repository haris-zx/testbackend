using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using crudOperation.Interface;
using BCrypt.Net;

using Microsoft.IdentityModel.Tokens;
using future.data;
using future.Models;
using future.Dto;


namespace crudOperation.Services
{
    public class AuthService : IAuthService
    {
        readonly ApplicationDbContext _context;
        readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

        }
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return Convert.ToBase64String(randomBytes);
        }
        public User AddUser(future.Dto.UserDto user)
        {
            if (string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
                throw new ArgumentException("Email and Password are required.");

            if (_context.Users.Any(u => u.Email == user.Email))
                throw new Exception("Email already registered.");

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);

            // Role is already enum
            future.Models.Role roleEnum = (future.Models.Role)user.Role;

            var addUser = new User
            {
                Email = user.Email,
                Password = hashedPassword,
                Role = roleEnum,
                OrgId = user.OrgId,
                CreatedAt = DateTime.UtcNow
            };

            // Generate JWT
            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
        new Claim("Email", addUser.Email),
        new Claim(ClaimTypes.Role, addUser.Role.ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: signIn
            );

            addUser.Token = new JwtSecurityTokenHandler().WriteToken(token);

            // Generate refresh token
            addUser.RefreshToken = GenerateRefreshToken();

            _context.Users.Add(addUser);
            _context.SaveChanges();

            return addUser;
        }
        public object LoginRequest(LoginRequestDto login)
        {
            if (string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                return "Invalid input";

            var loginUser = _context.Users.SingleOrDefault(s => s.Email == login.Email);
            if (loginUser == null)
                return "not registered";

            bool check = BCrypt.Net.BCrypt.Verify(login.Password, loginUser.Password);

            if (check)
            {
                string roleName = loginUser.Role.ToString();  
                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
            new Claim("Id", loginUser.Id.ToString()),
            new Claim("Email", loginUser.Email),
            new Claim(ClaimTypes.Role, roleName)
        };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    _configuration["Jwt:Issuer"],
                    _configuration["Jwt:Audience"],
                    claims,
                    expires: DateTime.UtcNow.AddMinutes(15),
                    signingCredentials: signIn);

                var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

                var refreshToken = GenerateRefreshToken();
                loginUser.RefreshToken = refreshToken;
                _context.SaveChanges();

                return new
                {
                    Id=loginUser.Id,
                    orgId=loginUser.OrgId,
                    Token = jwtToken,
                    RefreshToken = refreshToken,
                    Role = roleName
                };
            }
            else
            {
                return "wrong credential";
            }
        }


    }
}