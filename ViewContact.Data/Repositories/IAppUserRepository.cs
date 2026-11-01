
using ViewContact.DataAccess.Entities;

namespace ViewContact.DataAccess.Repositories
{
    public interface IAppUserRepository
    {
        Task<AppUser?> GetByUsernameAsync(string username);
        Task AddAsync(AppUser user);
        Task SaveChangesAsync();
    }
}
