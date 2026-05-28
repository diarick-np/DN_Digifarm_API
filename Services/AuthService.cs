using DN_Digifarm_API.Entities;
using DN_Digifarm_API.Entities.DN_Digifarm;
using DN_Digifarm_API.Repositories.Interfaces;
using DN_Digifarm_API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DN_Digifarm_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IUsertokenRepository _userTokenRepository;

        public AuthService(IConfiguration configuration, IUserRepository userRepository, IUsertokenRepository usertokenRepository)
        {
            _configuration = configuration;
            _userRepository = userRepository;
            _userTokenRepository = usertokenRepository;
        }

        public async Task<GlobalResponse<string>> logIn(LoginRequest request)
        {
            JwtSecurityToken token = new JwtSecurityToken();

            MstUser user = await _userRepository.getDataByEmail(request.email);

            if (user == null)
                return new GlobalResponse<string> { Error = "User Not Found" };

            string encryptedPassword = HashPasswordSHA256(request.password);

            if (user.Password != encryptedPassword)
                return new GlobalResponse<string> { Error = "User Not Found" };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                    new Claim(ClaimTypes.Email, request.email),
                    new Claim(ClaimTypes.Role, "Admin")
            };

            token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credentials);

            var existedToken = await _userTokenRepository.getUserToken(request.email);

            if (existedToken != null)
                await _userTokenRepository.delete(existedToken);

            UserToken newToken = new UserToken
            {
                Email = request.email,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                CreatedDate = DateTime.Now
            };
            var result = await _userTokenRepository.create(newToken);

            return new GlobalResponse<string> { Data = new JwtSecurityTokenHandler().WriteToken(token) };
        }

        public async Task<GlobalResponse<string>> logOut(string email)
        {
            var existedToken = await _userTokenRepository.getUserToken(email);

            if (existedToken != null)
                await _userTokenRepository.delete(existedToken);

            return new GlobalResponse<string> { Data = "Logout:Ok" };
        }

        private static string HashPasswordSHA256(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Ubah string ke byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Konversi byte array ke format string Hexadecimal
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public async Task<GlobalResponse<bool>> isTokenExisted(string token)
        {
            var existedToken = await _userTokenRepository.getUserToken(token);

            if (existedToken == null)
                return new GlobalResponse<bool> { Data = false };

            if (existedToken.CreatedDate.Value.AddMinutes(60) < DateTime.Now)
                return new GlobalResponse<bool> { Data = false };

            return new GlobalResponse<bool> { Data = true };
        }
    }
}
