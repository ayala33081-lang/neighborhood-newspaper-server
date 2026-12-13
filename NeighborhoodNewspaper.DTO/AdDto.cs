// AdDto.cs
namespace NeighborhoodNewspaper.DTO;

public class AdDto
{
    public int AdId { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerBusinessName { get; set; }
    public int SizeId { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public int? PreferredPlacementId { get; set; }
    public string? PreferredPlacementName { get; set; }
    public int? SourceAdId { get; set; }
    public string Track { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal ActualPrice { get; set; }
    public bool IsFiller { get; set; }
}