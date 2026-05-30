using LibraryManagement_API.ContactHelper;
using LibraryManagement_API.Data;
using LibraryManagement_API.Interface;
using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement_API.Services;

public class ContactRepository : IContactRepository
{
    
    private readonly ApplicationDbContext _dbcontext;

    public ContactRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }
    public async Task<Contact> CreateContact(CreateContactDto dto)
    {
        if (!NetworkHelper.IsValidPhoneNumber(dto.PhoneNumber))
        {
            throw new Exception("Phone number must be exactly 11 digits.");
        }

        var existingContact = await _dbcontext.Contacts
            .FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber);

        if (existingContact != null)
        {
            throw new Exception("Phone number already exists.");
        }

        var network = NetworkHelper.GetNetwork(dto.PhoneNumber);

        if (network == null)
        {
            throw new Exception(
                "Only MTN, GLO, Airtel and 9Mobile numbers are allowed."
            );
        }

        var contact = new Contact
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Network = network
        };

        await _dbcontext.Contacts.AddAsync(contact);
        await _dbcontext.SaveChangesAsync();

        return contact;
    }

    public async Task<IEnumerable<Contact>> GetAllContacts()
    {
        var contacts = await _dbcontext.Contacts.ToListAsync();
        return contacts;
    }

    public async Task<Contact?> GetContactById(int id)
    {
       var contact = await _dbcontext.Contacts.FirstOrDefaultAsync(x => x.Id == id);
       return contact;
    }

    public async Task<Contact?> GetContactByPhoneNumber(string phoneNumber)
    {
       var contact = await _dbcontext.Contacts
            .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
       return contact;
    }

    public async Task<IEnumerable<Contact>> GetContactsByNetwork(string network)
    {
        var contact = await _dbcontext.Contacts
            .Where(x => x.Network.ToLower() == network.ToLower())
            .ToListAsync();
        return contact;
    }

    public async Task<Contact?> UpdateContact(int id, Contact contact)
    {
        var contacts = await _dbcontext.Contacts .FirstOrDefaultAsync(x => x.Id == id);
        if (contacts == null) return null;
        if (!NetworkHelper.IsValidPhoneNumber(contacts.PhoneNumber))
        {
            throw new Exception( "Phone number must be exactly 11 digits.");
        }
        var duplicate = await _dbcontext.Contacts .AnyAsync(x => x.PhoneNumber == contacts.PhoneNumber && x.Id != id);
        if (duplicate)
        {
            throw new Exception( "Phone number already exists.");
        } 
        var network = NetworkHelper.GetNetwork(contacts.PhoneNumber);
        if (network == null)
        {
            throw new Exception( "Only MTN, GLO, Airtel and 9Mobile numbers are allowed.");
        } 
        contact.FullName = contacts.FullName;
        contact.PhoneNumber = contacts.PhoneNumber;
        contact.Network = network;
        
        _dbcontext.Contacts.Update(contact);
        await _dbcontext.SaveChangesAsync();
        return contact;
    }

    public async Task<bool> DeleteContact(int id)
    {
        var contact = await _dbcontext.Contacts .FirstOrDefaultAsync(x => x.Id == id);
        if (contact == null)
            return false;
       
        _dbcontext.Contacts.Remove(contact); 
        await _dbcontext.SaveChangesAsync();
        return true;
    }
}