using ContactsApp.DTOs;
using ContactsApp.Models;

namespace ContactsApp.Repositories
{
    public interface IContactRepository
    {
        Task<PagedResult<Contact>> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Contact?> GetByIdAsync(int id);
        Task<int> CreateAsync(Contact contact);
        Task<bool> UpdateAsync(Contact contact);
        Task<bool> DeleteAsync(int id);
    }
}