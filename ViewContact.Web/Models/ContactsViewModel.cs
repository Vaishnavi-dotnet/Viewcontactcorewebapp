
using ViewContact.DataAccess.Entities;

namespace ViewContact.Web.Models;

public class ContactsViewModel
{
    public List<Contact> Contacts { get; set; } = new();

    public Contact NewContact { get; set; } = new();
}
