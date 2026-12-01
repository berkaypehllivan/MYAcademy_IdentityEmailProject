namespace MYAcademy_IdentityEmailProject.ViewModels;

public class DraftMessageViewModel
{
    public int DraftId { get; set; }
    public string? ReceiverEmail { get; set; }
    public string Subject { get; set; }
    public string MessageDetail { get; set; }
    public bool IsStarred { get; set; }
    public DateTime LastUpdated { get; set; }
}
