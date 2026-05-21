using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using ProjectA.Database.Migrations;
using ProjectA.Domain.Interfaces;
using ProjectA.Domain.Models.Auth;
using ProjectA.Domain.Models.HelperModels;
using System.ClientModel.Primitives;

namespace ProjectA.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestModel requestModel)
        {

            _logger.LogInformation("[AuthController] [register] | Start Task...");
            var response = await _authService.RegisterAsync(requestModel);

            if (response.IsError)
            {
                if (response.ResponseType == EnumResponseType.ValidationError)
                {
                    return StatusCode(400,response);
                }

                if (response.ResponseType == EnumResponseType.Panding)
                {
                    return StatusCode(102,response);
                }

                if (response.ResponseType == EnumResponseType.ValidationError)
                {
                    return StatusCode(500, response);
                }
            }
            _logger.LogInformation("[AuthController][register] | Register Completed...");
            return Ok(response);
            
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestModel request)
        {
            _logger.LogInformation("[AuthController] [Login] | Start Login ...");
            var response =await _authService.LoginAsync(request);
            if (response.IsError)
            {
                if (response.ResponseType == EnumResponseType.ValidationError)
                {
                    return StatusCode(400, response);
                }

                if (response.ResponseType == EnumResponseType.Panding)
                {
                    return StatusCode(102, response);
                }

                if (response.ResponseType == EnumResponseType.ValidationError)
                {
                    return StatusCode(500, response);
                }
            }
            _logger.LogInformation("[AuthController] [Login] LoginSuccess");
            return Ok(response);
        }
    }
}
