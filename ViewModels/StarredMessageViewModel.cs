namespace MYAcademy_IdentityEmailProject.ViewModels;

public class StarredMessageViewModel
{
    public Guid MessageId { get; set; }
    public string Box { get; set; } = string.Empty;
    public string CounterpartEmail { get; set; } = string.Empty;
    public string CounterpartFullName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string MessageDetail { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
    public bool IsRead { get; set; }
    public List<MessageCategoryViewModel> Categories { get; set; } = new();
    public List<MessageTagViewModel> Tags { get; set; } = new();
}
