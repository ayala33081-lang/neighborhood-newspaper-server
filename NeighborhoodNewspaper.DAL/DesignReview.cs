using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class DesignReview
{
    public int DesignReviewId { get; set; }
    public int DesignVersionId { get; set; }
    public int ReviewerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    [ForeignKey(nameof(DesignVersionId))]
    public DesignVersion DesignVersion { get; set; } = null!;

    [ForeignKey(nameof(ReviewerId))]
    public User Reviewer { get; set; } = null!;
}