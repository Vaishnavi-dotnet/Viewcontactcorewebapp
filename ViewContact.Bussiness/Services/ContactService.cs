
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;

namespace ViewContact.Bussiness.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _contactRepository;

    public ContactService(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    public async Task<List<Contact>> GetAllAsync()
    {
        return await _contactRepository.GetAllAsync();
    }

    public async Task<Contact?> GetByIdAsync(int id)
    {
        return await _contactRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Contact contact)
    {
        await _contactRepository.AddAsync(contact);

        await _contactRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(Contact contact)
    {
        _contactRepository.Update(contact);
        await _contactRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var contact = await _contactRepository.GetByIdAsync(id);

        if (contact == null)
        {
            return;
        }

        _contactRepository.Delete(contact);
        await _contactRepository.SaveChangesAsync();
    }
}
