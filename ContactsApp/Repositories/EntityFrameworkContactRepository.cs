using ContactsApp.Data;
using ContactsApp.DTOs;
using ContactsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactsApp.Repositories
{
    public class EntityFrameworkContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;
        public EntityFrameworkContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Contact>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = _context.Contacts.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search) || c.MobilePhone.Contains(search));
            }
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Contact>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = page,
                PageSize = pageSize
            };
        }

        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _context.Contacts.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<int> CreateAsync(Contact contact)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return contact.Id;
        }

        public async Task<bool> UpdateAsync(Contact contact)
        {
            var existing = await _context.Contacts.FindAsync(contact.Id);
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(contact);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}