
using Microsoft.AspNetCore.Identity;
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;

namespace ViewContact.Bussiness.Services
{
    public class AppUserAuthService : IAppUserAuthService
    {
        private readonly IAppUserRepository _appUserRepository;
        private readonly PasswordHasher<AppUser> _passwordHasher;

        public AppUserAuthService(IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            _passwordHasher = new PasswordHasher<AppUser>();
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            username = username.Trim();

            var existingUser =
                await _appUserRepository.GetByUsernameAsync(username);

            if (existingUser != null)
            {
                return false;
            }

            var user = new AppUser
            {
                Username = username
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, password);

            await _appUserRepository.AddAsync(user);
            await _appUserRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ValidateLoginAsync(
            string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            var user = await _appUserRepository
                .GetByUsernameAsync(username.Trim());

            if (user == null)
            {
                return false;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, password);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
