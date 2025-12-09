using System.Security.Claims;
using crudOperation.Interface;
using crudOperation.Services;
using future.data;
using future.Dto;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace future.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class UserController : ControllerBase
    {

        private readonly IAuthService _service;
        readonly ApplicationDbContext _context;
        readonly IConfiguration _configuration;

        public UserController(IAuthService service, ApplicationDbContext context, IConfiguration configuration)
        {
            _service = service;
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]

        public IActionResult AddUser([FromBody] UserDto user)
        {
            var addUser = _service.AddUser(user);
            return Ok(addUser);

        }
        [HttpPost("login")]

        public IActionResult Login(LoginRequestDto login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid input");
            }

            var userLogin = _service.LoginRequest(login);
            return Ok(userLogin);
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] TokenRequest request)
        {
            var result = _service.Refresh(request.RefreshToken);
            return Ok(result);
        }


       
    }
}
