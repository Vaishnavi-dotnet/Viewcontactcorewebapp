
using Microsoft.AspNetCore.Identity;
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;

namespace ViewContact.Bussiness.Services;

public class AdminAuthService : IAdminAuthService
{
    private readonly IAdminUserRepository _adminUserRepository;
    private readonly PasswordHasher<AdminUser> _passwordHasher;

    public AdminAuthService(
        IAdminUserRepository adminUserRepository)
    {
        _adminUserRepository = adminUserRepository;
        _passwordHasher = new PasswordHasher<AdminUser>();
    }

    public async Task<bool> ValidateLoginAsync(
        string username,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        var admin = await _adminUserRepository
            .GetByUsernameAsync(username.Trim());

        if (admin == null)
        {
            return false;
        }

        var result = _passwordHasher.VerifyHashedPassword(
            admin,
            admin.PasswordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}
