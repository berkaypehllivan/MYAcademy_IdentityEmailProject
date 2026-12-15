public class SidebarViewModel
{
    public int UnreadInboxCount { get; set; }
    public int SentCount { get; set; }
    public int DraftCount { get; set; }
    public int StarredCount { get; set; }
    public int TrashCount { get; set; }
    public bool CanManageCategories { get; set; }
    public List<CategoryItemViewModel> Categories { get; set; } = new();
    public List<TagItemViewModel> Tags { get; set; } = new();

}

public class CategoryItemViewModel
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int MessageCount { get; set; }
}

public class TagItemViewModel
{
    public int TagId { get; set; }
    public string TagName { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
    public int MessageCount { get; set; }
}