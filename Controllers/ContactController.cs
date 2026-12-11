using ContactsHtmxApp.Data;
using ContactsHtmxApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactsHtmxApp.Controllers;

public sealed class ContactController : Controller
{
    private readonly ContactDbContext _db;

    public ContactController(ContactDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var contacts = await _db.Contacts
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

        var model = new ContactIndexViewModel
        {
            InitialContacts = contacts,
            TotalCount = contacts.Count
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? query, CancellationToken ct)
    {
        IQueryable<Contact> q = _db.Contacts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var trimmed = query.Trim();
            q = q.Where(c =>
                c.Name.Contains(trimmed) ||
                (c.Email != null && c.Email.Contains(trimmed)) ||
                (c.Phone != null && c.Phone.Contains(trimmed)));
        }

        var results = await q.OrderBy(c => c.Id).ToListAsync(ct);
        return PartialView("_ContactRows", results);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Contact contact, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(contact.Name))
        {
            return BadRequest("Name is required.");
        }

        contact.Name = contact.Name.Trim();
        contact.Email = string.IsNullOrWhiteSpace(contact.Email) ? null : contact.Email.Trim();
        contact.Phone = string.IsNullOrWhiteSpace(contact.Phone) ? null : contact.Phone.Trim();

        _db.Contacts.Add(contact);
        await _db.SaveChangesAsync(ct);

        var count = await _db.Contacts.CountAsync(ct);

        Response.Headers["HX-Trigger"] = "contactCreated";

        var rowHtml = await this.RenderPartialViewToStringAsync("_SingleRow", contact);
        var oobCountHtml = $"<span id=\"contact-count\" class=\"badge bg-primary\" hx-swap-oob=\"true\">{count}</span>";

        return Content(rowHtml + oobCountHtml, "text/html");
    }

    [HttpGet]
    public async Task<IActionResult> EditRow(int id, CancellationToken ct)
    {
        var contact = await _db.Contacts.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        if (contact is null)
        {
            return NotFound();
        }

        return PartialView("_EditRow", contact);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateRow(int id, Contact input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            return BadRequest("Name is required.");
        }

        var contact = await _db.Contacts.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (contact is null)
        {
            return NotFound();
        }

        contact.Name = input.Name.Trim();
        contact.Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim();
        contact.Phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim();

        await Task.Delay(300, ct);
        await _db.SaveChangesAsync(ct);

        return PartialView("_SingleRow", contact);
    }
}