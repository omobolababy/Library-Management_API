using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;

namespace LibraryManagement_API.Interface;

public interface IContactRepository
{
    Task<Contact> CreateContact(CreateContactDto dto);

    Task<IEnumerable<Contact>> GetAllContacts();

    Task<Contact> GetContactById(int id);

    Task<Contact> GetContactByPhoneNumber(string phoneNumber);

    Task<IEnumerable<Contact>> GetContactsByNetwork(string network);

    Task<Contact> UpdateContact(int id, Contact contact);

    Task<bool> DeleteContact(int id);
}