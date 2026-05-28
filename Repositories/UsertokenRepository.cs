using DN_Digifarm_API.Contexts;
using DN_Digifarm_API.Entities.DN_Digifarm;
using DN_Digifarm_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DN_Digifarm_API.Repositories
{
    public class UsertokenRepository : IUsertokenRepository
    {
        readonly DigifarmDbContext _dbContext;

        public UsertokenRepository(DigifarmDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserToken> create(UserToken entity)
        {
            var result = await _dbContext.UserTokens.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<UserToken> delete(UserToken entity)
        {
            var result = _dbContext.UserTokens.Remove(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<UserToken> getUserToken(string token)
        {
            var result = await _dbContext.UserTokens.FirstOrDefaultAsync(u => u.Token == token);
            return result;
        }
        public async Task<UserToken> getUserTokenByEmail(string email)
        {
            var result = await _dbContext.UserTokens.FirstOrDefaultAsync(u => u.Email == email);
            return result;
        }
    }
}
