using DN_Digifarm_API.Contexts;
using DN_Digifarm_API.Entities.DN_Digifarm;
using DN_Digifarm_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DN_Digifarm_API.Repositories
{
    public class UserRepository : IUserRepository
    {
        readonly DigifarmDbContext _dbContext;

        public UserRepository(DigifarmDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MstUser> create(MstUser entity)
        {
            var result = await _dbContext.MstUsers.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<MstUser> update(MstUser entity)
        {
            await _dbContext.MstUsers
                .Where(u => u.Email == entity.Email)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.Password, entity.Password)
                .SetProperty(u => u.FirstName, entity.FirstName)
                .SetProperty(u => u.LastName, entity.LastName)
                .SetProperty(u => u.Phone, entity.Phone)
            );
            await _dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task<MstUser> delete(MstUser entity)
        {
            var result = _dbContext.MstUsers.Remove(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<MstUser> getDataByEmail(string email)
        {
            var result = await _dbContext.MstUsers.FirstOrDefaultAsync(m => m.Email == email);
            await _dbContext.SaveChangesAsync();
            return result;
        }

        public async Task<List<MstUser>> getList()
        {
            var result = await _dbContext.MstUsers.ToListAsync();
            return result;
        }
    }
}
