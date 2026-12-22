using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public record FileContent(Stream Stream, string FileName, string MimeType);

public interface IFileService
{
    Task<List<FileDto>> GetAllAsync();
    Task<FileDto?> GetByIdAsync(int id);
    Task<List<FileDto>> GetByAdIdAsync(int adId);
    Task<List<FileDto>> GetByMessageIdAsync(int messageId);
    Task<FileDto> UploadAsync(FilePostDto dto, Stream content);
    Task<FileDto> UploadUnattachedAsync(FilePostDto dto, Stream content);
    Task<FileContent?> DownloadAsync(int id);
    Task<bool> UpdateAsync(int id, FileUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}