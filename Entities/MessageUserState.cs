namespace MYAcademy_IdentityEmailProject.Entities;

public class MessageUserState
{
    public int Id { get; set; }
    public Guid MessageId { get; set; }
    public string AppUserId { get; set; }

    public bool IsRead { get; set; }
    public bool IsStarred { get; set; }
    public bool IsDeleted { get; set; }

    public Message Message { get; set; }
    public AppUser AppUser { get; set; }
}
