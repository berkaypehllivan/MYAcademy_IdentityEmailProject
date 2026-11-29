using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmailProject.Models;


public class ForwardMessageViewModel
{
    public int OriginalMessageId { get; set; }

    [Required(ErrorMessage = "Alıcı e-postası zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string To { get; set; }

    public string? Note { get; set; }
}
