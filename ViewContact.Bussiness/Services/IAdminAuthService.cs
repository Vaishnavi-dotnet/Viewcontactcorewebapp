
namespace ViewContact.Bussiness.Services;

public interface IAdminAuthService
{
    Task<bool> ValidateLoginAsync(string username, string password);
}
