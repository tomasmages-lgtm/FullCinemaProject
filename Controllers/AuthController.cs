using CinemaWebAppliation.Models;
using CinemaWebApplication.DTOS.Request;
using CinemaWebApplication.Services;
using CinemaWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CinemaWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        // we do injection and it has been registered already
        private readonly IEmailSender _emailSender;
        private readonly IAccessTokenService _tokenService;
        public AuthController(UserManager<ApplicationUser> userManager, IEmailSender emailSender, IAccessTokenService tokenService, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _tokenService = tokenService; // dont forget registeration
            _signInManager = signInManager;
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

            await _emailSender.SendEmailAsync(RegisteredUser.Email, "Confirm Your Email", $"Please Click Here To <a href='{ConfirmationLink}'> Confirm </a> ");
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

        [HttpGet("ResendEmail")]
        public async Task<IActionResult> ResendConfirmationEmail(ResendConfirmationEmailDto resendConfirmationEmailDto) {
            var user = await _userManager.FindByEmailAsync(resendConfirmationEmailDto.Email);

            if (user == null || user.EmailConfirmed)
            {
                return Ok(
                    "If the account requires confirmation, an email will be sent.");
            }
            // اوعا تبين للعدوووووووووووووووو نقطه
             
            var Token =await _userManager.GenerateEmailConfirmationTokenAsync(user);
            // I need to encode it to send it in link format string safe
            var EncodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(Token));
            // Now i will Create ConfirmationLink
            var ConfirmationLink = "https://localhost:7005/api/Identity/Auth/ConfirmEmail" + $"?userId={user.Id}&Token={EncodedToken}";

            await _emailSender.SendEmailAsync(user.Email, "Confirm Your Email", $"Please Click Here To <a href='{ConfirmationLink}'> Confirm </a>");
            return Ok("If Account Needs Confirmation ,Email Confirmartion Will be Sent");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            // Find User
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null) return Unauthorized("Invalid Email or Password");
            // Check Email Confirmation
            if (!await _userManager.IsEmailConfirmedAsync(user)) return Unauthorized("Plz Confirm Your Email");
            //CheckPassword
            var Result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);
            if (Result.IsLockedOut) return Unauthorized("Your Account is Temporarily Locked");
            if (!Result.Succeeded) return Unauthorized("Invalid Email or Password");

            // Generate Token
            var Token=await _tokenService.GenerateJWTToken(user);
            return Ok(Token);// Waiting to Create Login Response
        }

        //[HttpPost("ForgetPassword")]
        //public Task<IActionResult> ForgetPassword(ForgetPasswordDto forgetPasswordDto) { 


        //}




        [Authorize]
        [HttpGet("Test")]
        public IActionResult Test() {
            return Ok("I Know You ✅");
        }





    }
}
