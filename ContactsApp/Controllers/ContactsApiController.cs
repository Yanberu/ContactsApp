using ContactsApp.DTOs;
using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactsApp.Controllers
{
    [Route("api/contacts")]   
    [ApiController]
    public class ContactsApiController : ControllerBase
    {
        private readonly ContactService _contactService;
        public ContactsApiController(ContactService contactService)
        {
            _contactService = contactService;
        }


        [HttpGet]
        public async Task<ActionResult<PagedResult<Contact>>> GetPaged(int page = 1, int pageSize = 10, string? search = null)
        {
            var result = await _contactService.GetPagedContactsAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contact>> Get(int id)
        {
            var contact = await _contactService.GetContactByIdAsync(id);
            if (contact == null) return NotFound();
            return Ok(contact);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Contact contact)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var id = await _contactService.CreateContactAsync(contact);
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Contact contact)
        {
            if (id != contact.Id) return BadRequest("ID mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var success = await _contactService.UpdateContactAsync(contact);
            if (!success) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _contactService.DeleteContactAsync(id);
            if (!success) return NotFound();
            return Ok();
        }
    }
}