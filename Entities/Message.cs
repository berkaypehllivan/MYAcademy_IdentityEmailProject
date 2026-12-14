using MYAcademy_IdentityEmailProject.Entities.Enums;

namespace MYAcademy_IdentityEmailProject.Entities;

public class Message
{
    public Guid Id { get; set; }
    public string? ReceiverEmail { get; set; }
    public string SenderEmail { get; set; }
    public string Subject { get; set; }
    public DateTime SendDate { get; set; }
    public string MessageDetail { get; set; }
    public MessageStatus Status { get; set; } = MessageStatus.Draft;

    public List<MessageCategory> MessageCategories { get; set; }
    public List<MessageTag> MessageTags { get; set; }

    public List<MessageUserState> UserStates { get; set; } = new();
}
