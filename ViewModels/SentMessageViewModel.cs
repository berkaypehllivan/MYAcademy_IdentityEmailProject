namespace MYAcademy_IdentityEmailProject.ViewModels;

public class SentMessageViewModel
{
    public Guid MessageId { get; set; }
    public string ReceiverFullName { get; set; }
    public string ReceiverEmail { get; set; }
    public string Subject { get; set; }
    public string MessageDetail { get; set; }
    public DateTime SendDate { get; set; }
    public bool IsStarred { get; set; }
    public List<MessageCategoryViewModel> Categories { get; set; } = new();
    public List<MessageTagViewModel> Tags { get; set; } = new();
}
