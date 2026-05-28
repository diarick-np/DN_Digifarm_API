using DN_Digifarm_API.Entities;
using DN_Digifarm_API.Entities.DN_Digifarm;

namespace DN_Digifarm_API.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<GlobalResponse<string>> logIn (LoginRequest request);
        public Task<GlobalResponse<string>> logOut(string email);
        public Task<GlobalResponse<bool>> isTokenExisted(string token);
    }
}
