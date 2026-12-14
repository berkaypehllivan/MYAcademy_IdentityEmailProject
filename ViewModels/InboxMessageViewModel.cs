namespace MYAcademy_IdentityEmailProject.ViewModels;

public class InboxMessageViewModel
{
    public Guid MessageId { get; set; }
    public string SenderFullName { get; set; }
    public string SenderEmail { get; set; }
    public string SenderInitials { get; set; }
    public string SenderAvatarClass { get; set; }
    public string Subject { get; set; }
    public string MessageDetail { get; set; }
    public DateTime SendDate { get; set; }
    public bool IsRead { get; set; }
    public bool IsStarred { get; set; }
    public bool IsSender { get; set; }
    public List<MessageCategoryViewModel> Categories { get; set; } = new();
    public List<MessageTagViewModel> Tags { get; set; } = new();
}

public class MessageCategoryViewModel
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}
public class MessageTagViewModel
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}
