using MYAcademy_IdentityEmailProject.ViewModels;

namespace MYAcademy_IdentityEmailProject.Services.Abstract;

public interface IProfileService
{
    Task<ProfileViewModel?> GetProfileAsync(string userId, string activeTab = "general");
    Task<(bool Succeeded, string ErrorMessage)> UpdateProfileAsync(string userId, UpdateProfileViewModel model);
    Task<(bool Succeeded, string ErrorMessage)> ChangePasswordAsync(string userId, ChangePasswordViewModel model);
}
