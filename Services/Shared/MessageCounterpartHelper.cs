using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.Services.Shared;

public class MessageCounterpartHelper
{
    private readonly EmailContext _context;

    public MessageCounterpartHelper(EmailContext context)
    {
        _context = context;
    }

    public record CounterpartInfo(bool IsSender, string CounterpartEmail, string CounterpartFullName);

    public async Task<Dictionary<Guid, CounterpartInfo>> ResolveAsync(List<MessageUserState> rows, string currentUserEmail)
    {
        var counterpartEmails = rows
            .Select(s => s.Message.SenderEmail == currentUserEmail ? s.Message.ReceiverEmail : s.Message.SenderEmail)
            .Where(e => e != null)
            .Distinct()
            .ToList();
        var users = await _context.Users
            .Where(u => counterpartEmails.Contains(u.Email))
            .ToDictionaryAsync(u => u.Email, u => $"{u.Name} {u.Surname}");

        return rows.ToDictionary(
            s => s.MessageId,
            s =>
            {
                var isSender = s.Message.SenderEmail == currentUserEmail;
                var counterpartEmail = isSender ? s.Message.ReceiverEmail : s.Message.SenderEmail;
                var counterpartName = currentUserEmail != null && users.TryGetValue(counterpartEmail, out var name)
                ? name : counterpartEmail ?? string.Empty;

                return new CounterpartInfo(isSender, counterpartEmail ?? string.Empty, counterpartName);
            });
    }
}
