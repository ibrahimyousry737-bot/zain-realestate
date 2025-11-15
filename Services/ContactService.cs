using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ContactResponseDto>> GetAllContactsAsync()
        {
            var contacts = await _context.Contacts
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();

            return contacts.Select(c => new ContactResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Message = c.Message,
                Subject = c.Subject,
                SubmittedAt = c.SubmittedAt,
                IsRead = c.IsRead
            }).ToList();
        }

        public async Task<ContactResponseDto?> GetContactByIdAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return null;

            return new ContactResponseDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                Message = contact.Message,
                Subject = contact.Subject,
                SubmittedAt = contact.SubmittedAt,
                IsRead = contact.IsRead
            };
        }

        public async Task<ContactResponseDto> CreateContactAsync(ContactCreateDto contactDto)
        {
            var contact = new Contact
            {
                Name = contactDto.Name,
                Email = contactDto.Email,
                Phone = contactDto.Phone ?? string.Empty,
                Message = contactDto.Message,
                Subject = contactDto.Subject ?? "General Inquiry",
                SubmittedAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            var createdContact = await GetContactByIdAsync(contact.Id);
            return createdContact!;
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;

            contact.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsUnreadAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;

            contact.IsRead = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteContactAsync(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null) return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ContactResponseDto>> GetUnreadContactsAsync()
        {
            var contacts = await _context.Contacts
                .Where(c => !c.IsRead)
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();

            return contacts.Select(c => new ContactResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Message = c.Message,
                Subject = c.Subject,
                SubmittedAt = c.SubmittedAt,
                IsRead = c.IsRead
            }).ToList();
        }

        public async Task<int> GetUnreadCountAsync()
        {
            return await _context.Contacts
                .CountAsync(c => !c.IsRead);
        }
    }
}



