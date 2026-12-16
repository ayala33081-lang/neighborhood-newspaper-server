using AutoMapper;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class AdStatusHistoryService : IAdStatusHistoryService
{
    private readonly IAdStatusHistoryRepository _repository;
    private readonly IAdRepository _ads;
    private readonly IMapper _mapper;

    public AdStatusHistoryService(IAdStatusHistoryRepository repository, IAdRepository ads, IMapper mapper)
    {
        _repository = repository;
        _ads = ads;
        _mapper = mapper;
    }

    public async Task<List<AdStatusHistoryDto>> GetAllAsync()
        => _mapper.Map<List<AdStatusHistoryDto>>(await _repository.GetAllAsync());

    public async Task<AdStatusHistoryDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? null : _mapper.Map<AdStatusHistoryDto>(item);
    }

    public async Task<List<AdStatusHistoryDto>> GetByAdIdAsync(int adId)
        => _mapper.Map<List<AdStatusHistoryDto>>(await _repository.GetByAdIdAsync(adId));

    // null = המודעה לא קיימת. ChangedAt נקבע ב-Repository
    public async Task<AdStatusHistoryDto?> AddAsync(AdStatusHistoryPostDto dto)
    {
        if (await _ads.GetByIdAsync(dto.AdId) == null) return null;

        var created = await _repository.LogChangeAsync(dto.AdId, dto.OldStatus, dto.NewStatus, dto.ChangedBy);
        var full = await _repository.GetByIdAsync(created.AdStatusHistoryId);
        return _mapper.Map<AdStatusHistoryDto>(full);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}