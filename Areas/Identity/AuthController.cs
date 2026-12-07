using CinemaWebAppliation.Models;
using CinemaWebApplication.DTOS.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CinemaWebApplication.Areas.Identity
{
    [Area("Identity")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        // we do injection and it has been registered already

        private readonly IEmailSender _emailSender;
        public AuthController(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var ExistingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            // Check if Email Already Exist
            if (ExistingUser != null)
            {
                return BadRequest("Email Already Exist");
            }
            // Create User
            var RegisteredUser = new ApplicationUser()
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };
            // i need to add this user in AspNetUserTable -> (UserTable in My DataBase)
            // and add his password in CreateAsync method whose UserManager to Hash his Password
            var Result = await _userManager.CreateAsync(RegisteredUser, registerDto.Password);
            if (!Result.Succeeded)
            {
                return BadRequest(Result.Errors);
            }
            // Generate Confirmation Token
            var Token = await _userManager.GenerateEmailConfirmationTokenAsync(RegisteredUser);
            // Encode Token For Url
            var EncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
            // Create ConfirmationLink
            var ConfirmationLink = "https://localhost:7005/api/Identity/Auth/ConfirmEmail" + $"?userId={RegisteredUser.Id}&token={EncodedToken}";
            // Send ConfirmationEmail

            await _emailSender.SendEmailAsync(RegisteredUser.Email, "Confirm Your Email", $"Please Confirm Your Email By Clicking this Link : {ConfirmationLink}");
            return Ok("Registeration Successfully PlZ Confirm Your Email");
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery]string userId, [FromQuery]string  token){
            var RegisteredUser =await _userManager.FindByIdAsync(userId);
            if (RegisteredUser is null) return BadRequest("Invalid Confirmation Link");

            // Decode Token
            var DecodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var Result =await _userManager.ConfirmEmailAsync(RegisteredUser, DecodedToken);

            if (!Result.Succeeded) return BadRequest("Email Confimartion Faild");
            return Ok("Email Confirmed Successfully");
        }

        [HttpPost("Login")]
        public IActionResult Login() {
            // قيد العمل 
            return Ok();
        }


    }
}
