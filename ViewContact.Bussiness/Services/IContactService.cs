
using ViewContact.DataAccess.Entities;

namespace ViewContact.Bussiness.Services;

public interface IContactService
{
    Task<List<Contact>> GetAllAsync();

    Task<Contact?> GetByIdAsync(int id);

    Task AddAsync(Contact contact);

    Task UpdateAsync(Contact contact);

    Task DeleteAsync(int id);
}
