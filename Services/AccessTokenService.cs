using CinemaWebAppliation.Models;
using CinemaWebApplication.Services.Interfaces;
using CinemaWebApplication.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CinemaWebApplication.Services
{
    public class AccessTokenService: IAccessTokenService
    {
        private readonly TokenSettings _TokenSettings;
        private readonly UserManager<ApplicationUser> _userManager;
        public AccessTokenService(IOptions <TokenSettings> tokenSettings, UserManager<ApplicationUser> userManager)
        {

            _userManager = userManager;
            _TokenSettings = tokenSettings.Value;
        }
        public async Task<string> GenerateJWTToken(ApplicationUser user) {

            List<Claim> UserClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.UserName)
            };
            var UserRoles =await _userManager.GetRolesAsync(user);
            foreach (var Role in UserRoles)
            {
                UserClaims.Add(new Claim(ClaimTypes.Role, Role));
            }

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_TokenSettings.SecretKey));
            var Cred = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken Token = new JwtSecurityToken(
                issuer:_TokenSettings.Issuer,
                claims: UserClaims,
                expires: DateTime.UtcNow.AddMinutes(_TokenSettings.DurationMinutes),
                signingCredentials: Cred
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }
}
