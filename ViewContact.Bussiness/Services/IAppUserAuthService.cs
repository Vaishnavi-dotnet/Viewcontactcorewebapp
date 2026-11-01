
namespace ViewContact.Bussiness.Services
{
    public interface IAppUserAuthService
    {
        Task<bool> RegisterAsync(string username, string password);
        Task<bool> ValidateLoginAsync(string username, string password);
    }
}
