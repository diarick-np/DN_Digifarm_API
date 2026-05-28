using DN_Digifarm_API.Entities.DN_Digifarm;

namespace DN_Digifarm_API.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<List<MstUser>> getList();
        public Task<MstUser> getDataByEmail(string email);
        public Task<MstUser> create(MstUser entity);
        public Task<MstUser> update(MstUser entity);
        public Task<MstUser> delete(MstUser entity);
    }
}
