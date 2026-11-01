
using ViewContact.DataAccess.Entities;

namespace ViewContact.DataAccess.Repositories;

public interface IContactRepository
{
    Task<List<Contact>> GetAllAsync();
    Task<Contact?> GetByIdAsync(int id);
    Task AddAsync(Contact contact);
    void Update(Contact contact);
    void Delete(Contact contact);
    Task SaveChangesAsync();
}
