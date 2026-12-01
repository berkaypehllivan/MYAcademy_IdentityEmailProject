using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.ViewComponents.MessageLayoutViewComponents;

public class _MessageLayoutSidebarComponentPartial : ViewComponent
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;

    public _MessageLayoutSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return View(new SidebarViewModel());

        var userEmail = user.Email;

        var model = new SidebarViewModel
        {
            UnreadInboxCount = await _context.Messages
            .CountAsync(x => x.ReceiverEmail == userEmail && !x.IsDraft && !x.DeletedByReceiver && !x.IsRead),

            SentCount = await _context.Messages
            .CountAsync(x => x.SenderEmail == userEmail && !x.IsDraft && !x.DeletedBySender && !x.IsRead),

            DraftCount = await _context.Messages
            .CountAsync(x => x.SenderEmail == userEmail && x.IsDraft && !x.DeletedBySender),

            StarredCount = await _context.Messages
            .CountAsync(x => x.IsStarred && !x.IsDraft &&
            ((x.ReceiverEmail == userEmail && !x.DeletedByReceiver) ||
            (x.SenderEmail == userEmail && !x.DeletedBySender))),

            TrashCount = await _context.Messages
            .CountAsync(x =>
            (x.SenderEmail == userEmail && x.DeletedBySender && !x.PurgedBySender) ||
            (!x.IsDraft && x.ReceiverEmail == userEmail && x.DeletedByReceiver && !x.PurgedByReceiver)),

            Categories = await _context.Categories
            .Select(c => new CategoryItemViewModel
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                MessageCount = _context.Messages.Count(m =>
                m.CategoryId == c.CategoryId &&
                m.ReceiverEmail == userEmail &&
                !m.DeletedByReceiver)
            })
            .ToListAsync()
        };

        return View(model);
    }
}
