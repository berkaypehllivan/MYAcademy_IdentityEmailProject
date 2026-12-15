using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.ViewModels;


public class ForwardMessageViewModel
{
    public Guid OriginalMessageId { get; set; }
    public string Box { get; set; } = "Inbox";

    [Required(ErrorMessage = "Alıcı e-postası zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string To { get; set; }

    public string? Note { get; set; }
    public List<int> SelectedCategoryIds { get; set; } = new();
}
