namespace NeighborhoodNewspaper.DTO;

// ImageFileId נקבע ב-BLL. ImageUrl נקבע ב-Controller, כי רק הוא מכיר את נתיבי ה-API
public class AdWithImageDto : AdDto
{
    public int? ImageFileId { get; set; }
    public string? ImageUrl { get; set; }
}