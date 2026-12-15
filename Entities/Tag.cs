namespace MYAcademy_IdentityEmailProject.Entities;

public class Tag
{
    public int TagId { get; set; }
    public string AppUserId { get; set; }
    public string TagName { get; set; }
    public string? ColorHex { get; set; }

    public AppUser AppUser { get; set; }
    public List<MessageTag> MessageTags { get; set; } = new();
}

public class MessageTag
{
    public Guid MessageId { get; set; }
    public int TagId { get; set; }

    public Message Message { get; set; }
    public Tag Tag { get; set; }
}