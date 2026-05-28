using DN_Digifarm_API.Entities.DN_Digifarm;

namespace DN_Digifarm_API.Repositories.Interfaces
{
    public interface IUsertokenRepository
    {
        public Task<UserToken> getUserToken(string token);
        public Task<UserToken> getUserTokenByEmail(string email);
        public Task<UserToken> create(UserToken entity);
        public Task<UserToken> delete(UserToken entity);
    }
}
