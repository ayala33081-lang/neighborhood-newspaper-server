namespace NeighborhoodNewspaper.DTO;

public class CustomerProfileWithLogoDto : CustomerProfileDto
{
    public int? LogoFileId { get; set; }
    public string? LogoUrl { get; set; }
}