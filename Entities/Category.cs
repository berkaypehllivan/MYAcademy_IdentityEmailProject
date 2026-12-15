namespace MYAcademy_IdentityEmailProject.Entities;

public class Category
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string? ColorHex { get; set; }
    public List<MessageCategory> MessageCategories { get; set; }
}