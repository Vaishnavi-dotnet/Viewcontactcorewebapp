
using Microsoft.EntityFrameworkCore;
using ViewContact.DataAccess.Context;
using ViewContact.DataAccess.Entities;

namespace ViewContact.DataAccess.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly ApplicationDbContext _context;

    public AdminUserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AdminUser?> GetByUsernameAsync(string username)
    {
        return await _context.AdminUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<List<AdminUser>> GetAllAsync()
    {
        return await _context.AdminUsers
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .ToListAsync();
    }
}
