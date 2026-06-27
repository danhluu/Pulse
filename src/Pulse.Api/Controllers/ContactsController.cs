using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/contacts")]
public class ContactsController : ControllerBase
{
    private readonly PulseDbContext dbContext;

    public ContactsController(PulseDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Contact>>> GetContacts(CancellationToken cancellationToken)
    {
        return Ok(await dbContext.Contacts.OrderBy(contact => contact.Name).ToListAsync(cancellationToken));
    }

    [HttpPatch("{id:guid}/role")]
    public async Task<ActionResult<Contact>> UpdateRole(Guid id, UpdateContactRoleRequest request, CancellationToken cancellationToken)
    {
        var contact = await dbContext.Contacts.FindAsync(new object?[] { id }, cancellationToken);
        if (contact is null)
        {
            return NotFound();
        }

        contact.Role = request.Role;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(contact);
    }
}

public record UpdateContactRoleRequest(ContactRole Role);
