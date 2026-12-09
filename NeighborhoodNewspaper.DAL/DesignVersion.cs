using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class DesignVersion
{
    public int DesignVersionId { get; set; }
    public int DesignTaskId { get; set; }
    public int FileId { get; set; }
    public int VersionNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    [ForeignKey(nameof(DesignTaskId))]
    public DesignTask DesignTask { get; set; } = null!;

    [ForeignKey(nameof(FileId))]
    public FileRecord File { get; set; } = null!;

    public ICollection<DesignReview> Reviews { get; set; } = new List<DesignReview>();
}