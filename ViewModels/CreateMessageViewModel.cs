using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.ViewModels;

public class CreateMessageViewModel
{
    public Guid? DraftId { get; set; }

    [Required(ErrorMessage = "Alıcı e-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string ReceiverEmail { get; set; }

    [Required(ErrorMessage = "Konu zorunludur.")]
    public string Subject { get; set; }

    [Required(ErrorMessage = "Mesaj içeriği boş bırakılamaz.")]
    public string MessageDetail { get; set; }
    public List<int> SelectedCategoryIds { get; set; } = new();
}
