namespace MYAcademy_IdentityEmailProject.ViewModels;

public class CategoryFilterChip
{
    public string Label { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
    public bool IsActive { get; set; }
    public Dictionary<string, string> RouteValues { get; set; } = new();
}

public class CategoryFilterBarViewModel
{
    public string ActionName { get; set; } = string.Empty;
    public List<CategoryFilterChip> Chips { get; set; } = new();
}