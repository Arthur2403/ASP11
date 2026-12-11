using ContactsHtmxApp.Models;

public sealed class ContactIndexViewModel
{
    public IReadOnlyList<Contact> InitialContacts { get; init; } = [];
    public int TotalCount { get; init; }
}