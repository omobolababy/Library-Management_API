using LibraryManagement_API.Interface;
using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactController : ControllerBase
{
    private readonly IContactRepository _repository;

    public ContactController(IContactRepository repository)
    {
        _repository = repository;
    }
    
    [HttpGet("Get-All-Contacts")]
    public async Task<IActionResult> GetAllContacts()
    {
        var contacts = await _repository.GetAllContacts();
        return Ok(contacts);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetContactById(int id)
    {
        var contact = await _repository.GetContactById(id);
        if (contact == null)
            return NotFound("Contact not found");
        return Ok(contact);
    }
    
    [HttpPost("CreateContact")]
    public async Task<IActionResult> CreateContact(CreateContactDto dto)
    {
        try
        {
            var contact = await _repository.CreateContact(dto);
            return Ok(contact);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("GetAllContacts")]
    public async Task<IActionResult> GetAllContact()
    {
        var contacts = await _repository.GetAllContacts();
        return Ok(contacts);
    }

    [HttpGet("GetContactByPhoneNumber/{phoneNumber}")]
    public async Task<IActionResult> GetContactByPhoneNumber(string phoneNumber)
    {
        var contact = await _repository.GetContactByPhoneNumber(phoneNumber);

        if (contact == null)
        {
            return NotFound("Contact not found.");
        }

        return Ok(contact);
    }

    [HttpGet("GetContactsByNetwork/{network}")]
    public async Task<IActionResult> GetContactsByNetwork(string network)
    {
        var contacts = await _repository.GetContactsByNetwork(network);

        if (!contacts.Any())
        {
            return NotFound($"No contacts found for {network} network.");
        }

        return Ok(contacts);
    }
    
    [HttpPut("UpdateContact/{id}")]
    public async Task<IActionResult> UpdateContact(int id, Contact contact)
    {
        try
        {
            var updatedContact =
                await _repository.UpdateContact(id, contact);

            if (updatedContact == null)
            {
                return NotFound("Contact not found.");
            }

            return Ok(updatedContact);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpDelete("DeleteContact/{id}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var deleted = await _repository.DeleteContact(id);

        if (!deleted)
        {
            return NotFound("Contact not found.");
        }

        return Ok("Contact deleted successfully.");
    }
}