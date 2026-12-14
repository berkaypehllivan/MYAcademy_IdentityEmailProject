using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;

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
        if (user is null)
            return View(new SidebarViewModel());

        var userEmail = user.Email;
        var userId = user.Id;

        var model = new SidebarViewModel
        {
            UnreadInboxCount = await _context.MessageUserStates
                .CountAsync(s => s.AppUserId == userId && !s.IsDeleted && !s.IsRead
                    && s.Message.ReceiverEmail == userEmail && s.Message.Status == MessageStatus.Sent),

            SentCount = await _context.MessageUserStates
                .CountAsync(s => s.AppUserId == userId && !s.IsDeleted
                    && s.Message.SenderEmail == userEmail && s.Message.Status == MessageStatus.Sent),

            DraftCount = await _context.Messages
                .CountAsync(m => m.SenderEmail == userEmail && m.Status == MessageStatus.Draft),

            StarredCount = await _context.MessageUserStates
                .CountAsync(s => s.AppUserId == userId && s.IsStarred && !s.IsDeleted),

            TrashCount = await _context.MessageUserStates
                .CountAsync(s => s.AppUserId == userId && s.IsDeleted),

            CanManageCategories = string.Equals(user.Email, "berkaypehlivan75@gmail.com", StringComparison.OrdinalIgnoreCase),

            Categories = await _context.Categories
                .Select(c => new CategoryItemViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    MessageCount = _context.MessageUserStates.Count(s =>
                        s.AppUserId == userId && !s.IsDeleted &&
                        s.Message.ReceiverEmail == userEmail)
                })
                .ToListAsync(),

            Tags = await _context.Tags
                .Where(t => t.AppUserId == userId)
                .Select(t => new TagItemViewModel
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    ColorHex = t.ColorHex,
                    MessageCount = _context.MessageTags.Count(mt =>
                    mt.TagId == t.TagId &&
                    _context.MessageUserStates.Any(s => s.MessageId == mt.MessageId && s.AppUserId == userId && !s.IsDeleted))
                })
                .ToListAsync()
        };

        return View(model);
    }
}
