namespace MYAcademy_IdentityEmailProject.ViewModels;

public class MessageDetailViewModel
{
    public Guid MessageId { get; set; }
    public string SenderFullName { get; set; }
    public string SenderEmail { get; set; }
    public string? ReceiverFullName { get; set; }
    public string ReceiverEmail { get; set; }
    public string Subject { get; set; }
    public string MessageDetail { get; set; }
    public DateTime SendDate { get; set; }
    public string? CategoryName { get; set; }
    public bool IsRead { get; set; }
    public string Box { get; set; }
    public string OriginalCategory { get; set; }
}
