using AutoMapper;
using BL.BL.Interface;
using BL.BL.Service;
using COMMAN_UTILITY.Logger;
using COMMAN_UTILITY.MessageLogger;
using DAL.Models;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Banking_TEST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region "Properties"

        private readonly IMapper mapper;
        private readonly IConfiguration config;
        private readonly IWebHostEnvironment host;
        private readonly IMessageLogger messageLogger;
        private IUserService service;

        #endregion

        public AuthController(IMapper mapper, IConfiguration config, IWebHostEnvironment host, IMessageLogger messageLogger)
        {
            this.mapper = mapper;
            this.config = config;
            this.host = host;
            this.messageLogger = messageLogger;

        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserDTO userDTO)

        {
            try
            {
                service = new UserService(mapper, config, messageLogger);
                var user = await service.Login(userDTO);
                if (user == null) return BadRequest("");


                // Create claims
                var claims = new[]
                {
     new Claim(ClaimTypes.GroupSid, user.Name ?? string.Empty),
     new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
     new Claim(ClaimTypes.SerialNumber, user.Id.ToString())
 };

                // Get token secret
                string tokenSecret = config["AppSettings:Token"];
                if (string.IsNullOrEmpty(tokenSecret))
                    return StatusCode(500, "JWT Token secret is missing");

                // Create token
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenSecret));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = GetExpireTime(),
                    SigningCredentials = creds
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);

                return Ok(new
                {
                    Token = tokenHandler.WriteToken(token),
                    User = user
                });
            }
            catch (Exception ex)
            {
                messageLogger.Log(ex);
                return StatusCode(500, ex.Message);
            }



        }

        /// <summary>
        /// Get Expire time for token.
        /// </summary>
        /// <returns></returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        public DateTime GetExpireTime()
        {
            return DateTime.UtcNow.AddMinutes(60);
        }
    }


}
