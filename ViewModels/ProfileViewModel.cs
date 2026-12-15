using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.ViewModels;

public class ProfileViewModel
{
    public string ActiveTab { get; set; } = "general";

    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public DateTime? LastCodeSentDate { get; set; }

    public int TotalInboxCount { get; set; }
    public int UnreadCount { get; set; }
    public int StarredCount { get; set; }
    public int SentCount { get; set; }

    public UpdateProfileViewModel ProfileInfo { get; set; } = new();
    public ChangePasswordViewModel PasswordInfo { get; set; } = new();
}

public class UpdateProfileViewModel
{
    [Required(ErrorMessage = "Ad alanı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad alanı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string Surname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon Numarası")]
    public string? PhoneNumber { get; set; }

    [MaxLength(250, ErrorMessage = "Hakkımda alanı en fazla 250 karakter olabilir.")]
    [Display(Name = "Unvan / Açıklama")]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Profil Fotoğrafı")]
    public IFormFile? ImageFile { get; set; }

    public bool RemoveImage { get; set; }
}
public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut şifrenizi giriniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Şifre")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Yeni şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre tekrarı zorunludur.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Yeni şifreler birbiriyle eşleşmiyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre (Tekrar)")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}