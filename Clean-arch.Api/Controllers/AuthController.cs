using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Clean_arch.Application.Users.Register;
using Clean_arch.Query.Users.GetByEmail;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Clean_arch.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        public AuthController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task <IActionResult> RegisterUser(RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Created("",result);
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            [FromQuery] string email,
            [FromQuery] string phoneNumber)
        {
            var user = await _mediator.Send(
                new GetUserByEmailQuery(email)
            );

            if (user == null)
                return Unauthorized("User not found.");

            if (user.PhoneNumber != phoneNumber)
                return Unauthorized("Invalid credentials.");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),

                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()
                )
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:SignInKey"]!));

            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256
            );

            var expireMinutes = _configuration.GetValue<int>(
                "JwtConfig:ExpireMinutes"
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtConfig:Issuer"],
                audience: _configuration["JwtConfig:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                AccessToken = tokenString,
                TokenType = "Bearer",
                ExpiresIn = expireMinutes * 60
            });
        }

    }
}
