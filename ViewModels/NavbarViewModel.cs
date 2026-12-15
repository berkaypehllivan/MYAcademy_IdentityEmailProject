namespace MYAcademy_IdentityEmailProject.ViewModels;

public class NavbarViewModel
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string? ImageUrl { get; set; }
    public NavbarNotificationViewModel Notifications { get; set; } = new();
}

public class NavbarNotificationItemViewModel
{
    public Guid MessageId { get; set; }
    public string SenderFullName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
}

public class NavbarNotificationViewModel
{
    public int UnreadCount { get; set; }
    public List<NavbarNotificationItemViewModel> Items { get; set; } = new();
}