namespace MYAcademy_IdentityEmailProject.Entities;

public class MessageCategory
{

    public Guid MessageId { get; set; }
    public int CategoryId { get; set; }

    public Message Message { get; set; }
    public Category Category { get; set; }
}
