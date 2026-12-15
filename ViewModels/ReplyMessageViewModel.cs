using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.ViewModels;

public class ReplyMessageViewModel
{
    public Guid OriginalMessageId { get; set; }

    [Required(ErrorMessage = "Yanıt içeriği boş olamaz.")]
    public string Body { get; set; }
    public List<int> SelectedCategoryIds { get; set; } = new();
}
