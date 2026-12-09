namespace NeighborhoodNewspaper.DAL;

public class IssuePlacement
{
    public int IssuePlacementId { get; set; }
    public int IssueId { get; set; }
    public int AdId { get; set; }
    public int PageNumber { get; set; }
    public string PositionOnPage { get; set; } = string.Empty;
    public bool IsManual { get; set; }
}