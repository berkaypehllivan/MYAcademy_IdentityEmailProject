using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;

namespace MYAcademy_IdentityEmailProject.Services.Shared;

public class MessageStateHelper
{
    private readonly EmailContext _context;

    public MessageStateHelper(EmailContext context)
    {
        _context = context;
    }

    public async Task<int> SoftDeleteForUserAsync(List<Guid> messageIds, string userId)
    {
        if (messageIds is null || messageIds.Count == 0) return 0;

        var states = await _context.MessageUserStates
            .Where(s => messageIds.Contains(s.MessageId) && s.AppUserId == userId && !s.IsDeleted)
            .ToListAsync();

        foreach (var s in states) s.IsDeleted = true;

        await _context.SaveChangesAsync();
        return states.Count;
    }
}
