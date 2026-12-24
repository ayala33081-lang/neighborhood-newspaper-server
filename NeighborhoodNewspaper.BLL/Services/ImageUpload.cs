namespace NeighborhoodNewspaper.BLL.Services;

// תמונה שהגיעה מהלקוח, בלי תלות ב-ASP.NET (ה-Controller ממיר אליה את ה-IFormFile)
public record ImageUpload(Stream Content, string FileName);