using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IContactService
    {
        Task<List<ContactResponseDto>> GetAllContactsAsync();
        Task<ContactResponseDto?> GetContactByIdAsync(int id);
        Task<ContactResponseDto> CreateContactAsync(ContactCreateDto contactDto);
        Task<bool> MarkAsReadAsync(int id);
        Task<bool> MarkAsUnreadAsync(int id);
        Task<bool> DeleteContactAsync(int id);
        Task<List<ContactResponseDto>> GetUnreadContactsAsync();
        Task<int> GetUnreadCountAsync();
    }
}



