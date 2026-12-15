using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Context;
using MYAcademy_IdentityEmailProject.Entities;
using MYAcademy_IdentityEmailProject.Entities.Enums;
using MYAcademy_IdentityEmailProject.Services.Abstract;
using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Concrete;

public class ProfileService : IProfileService
{
    private readonly EmailContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public ProfileService(EmailContext context, UserManager<AppUser> userManager, IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    public async Task<ProfileViewModel?> GetProfileAsync(string userId, string activeTab = "general")
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return null;

        var starredStates = _context.MessageUserStates
            .Where(s => s.AppUserId == userId && !s.IsDeleted);
        var inboxStates =
            from s in _context.MessageUserStates
            join m in _context.Messages on s.MessageId equals m.Id
            where s.AppUserId == user.Id && !s.IsDeleted
               && m.Status == MessageStatus.Sent && m.ReceiverEmail == user.Email
            select s;

        var sentCount = await _context.Messages
            .CountAsync(m => m.SenderEmail == user.Email);

        return new ProfileViewModel
        {
            ActiveTab = activeTab,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            EmailConfirmed = user.EmailConfirmed,
            LastCodeSentDate = user.LastCodeSentDate,

            TotalInboxCount = await inboxStates.CountAsync(),
            UnreadCount = await inboxStates.CountAsync(s => !s.IsRead),
            StarredCount = await starredStates.CountAsync(s => s.IsStarred),
            SentCount = sentCount,

            ProfileInfo = new UpdateProfileViewModel
            {
                Name = user.Name,
                Surname = user.Surname,
                UserName = user.UserName ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Description = user.Description,
                ImageUrl = user.ImageUrl
            }
        };
    }

    public async Task<(bool Succeeded, string ErrorMessage)> UpdateProfileAsync(string userId, UpdateProfileViewModel model)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return (false, "Kullanıcı bulunamadı.");

        if (!string.Equals(user.UserName, model.UserName, StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _userManager.FindByNameAsync(model.UserName);
            if (existing is not null && existing.Id != user.Id)
                return (false, "Bu kullanıcı adı zaten kullanılıyor.");

            user.UserName = model.UserName;
        }

        user.Name = model.Name;
        user.Surname = model.Surname;
        user.PhoneNumber = model.PhoneNumber;
        user.Description = model.Description;

        if (model.RemoveImage)
        {
            DeleteImageFile(user.ImageUrl);
            user.ImageUrl = null;
        }
        else if (model.ImageFile is { Length: > 0 })
        {
            DeleteImageFile(user.ImageUrl);
            user.ImageUrl = await SaveImageFileAsync(model.ImageFile);
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

        return (true, string.Empty);
    }

    public async Task<(bool Succeeded, string ErrorMessage)> ChangePasswordAsync(string userId, ChangePasswordViewModel model)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return (false, "Kullanıcı bulunamadı.");

        if (model.CurrentPassword == model.NewPassword)
            return (false, "Yeni şifreniz mevcut şifrenizle aynı olamaz.");

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
            return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

        return (true, string.Empty);
    }

    private void DeleteImageFile(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return;

        var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private async Task<string> SaveImageFileAsync(IFormFile file)
    {
        var folder = Path.Combine(_env.WebRootPath, "images", "profiles");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.CreateVersion7()}{Path.GetExtension(file.FileName)}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/profiles/{fileName}";
    }
}