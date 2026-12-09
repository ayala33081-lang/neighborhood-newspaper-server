namespace NeighborhoodNewspaper.DAL;

public class DesignVersion
{
    public int DesignVersionId { get; set; }
    public int DesignTaskId { get; set; }
    public int FileId { get; set; }
    public int VersionNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}