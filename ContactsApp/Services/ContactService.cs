using ContactsApp.DTOs;
using ContactsApp.Models;
using ContactsApp.Repositories;

namespace ContactsApp.Services
{
    public class ContactService
    {
        private readonly IContactRepository _repository;
        public ContactService(IContactRepository repository)
        {
            _repository = repository;
        }

        public Task<PagedResult<Contact>> GetPagedContactsAsync(int page, int pageSize, string? search = null)
            => _repository.GetPagedAsync(page, pageSize, search);

        public Task<Contact?> GetContactByIdAsync(int id)
            => _repository.GetByIdAsync(id);

        public Task<int> CreateContactAsync(Contact contact)
            => _repository.CreateAsync(contact);

        public Task<bool> UpdateContactAsync(Contact contact)
            => _repository.UpdateAsync(contact);

        public Task<bool> DeleteContactAsync(int id)
            => _repository.DeleteAsync(id);
    }
}