
using ViewContact.DataAccess.Entities;

namespace ViewContact.DataAccess.Repositories
{
    public interface IAdminUserRepository
    {
        Task<AdminUser?> GetByUsernameAsync(string username);

        Task<List<AdminUser>> GetAllAsync();
    }
}
