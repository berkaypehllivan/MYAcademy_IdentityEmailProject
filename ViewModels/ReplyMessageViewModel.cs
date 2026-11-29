using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.Models;

public class ReplyMessageViewModel
{
    public int OriginalMessageId { get; set; }

    [Required(ErrorMessage = "Yanıt içeriği boş olamaz.")]
    public string Body { get; set; }
}
