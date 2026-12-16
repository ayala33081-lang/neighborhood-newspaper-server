using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class ThreadService : IThreadService
{
    private readonly IThreadRepository _threads;
    private readonly ICustomerProfileRepository _customers;
    private readonly IAdRepository _ads;
    private readonly IMapper _mapper;

    public ThreadService(
        IThreadRepository threads,
        ICustomerProfileRepository customers,
        IAdRepository ads,
        IMapper mapper)
    {
        _threads = threads;
        _customers = customers;
        _ads = ads;
        _mapper = mapper;
    }

    public async Task<List<ThreadDto>> GetAllAsync()
        => _mapper.Map<List<ThreadDto>>(await _threads.GetAllAsync());

    public async Task<ThreadDetailsDto?> GetByIdAsync(int id)
    {
        var thread = await _threads.GetByIdAsync(id);
        return thread == null ? null : _mapper.Map<ThreadDetailsDto>(thread);
    }

    public async Task<List<ThreadDto>> GetByCustomerIdAsync(int customerId)
        => _mapper.Map<List<ThreadDto>>(await _threads.GetByCustomerIdAsync(customerId));

    public async Task<ThreadDto?> GetByAdIdAsync(int adId)
    {
        var thread = await _threads.GetByAdIdAsync(adId);
        return thread == null ? null : _mapper.Map<ThreadDto>(thread);
    }

    public async Task<ThreadDto?> GetGeneralByCustomerIdAsync(int customerId)
    {
        var thread = await _threads.GetGeneralByCustomerIdAsync(customerId);
        return thread == null ? null : _mapper.Map<ThreadDto>(thread);
    }

    // AdId ריק = שיחה כללית. אם השרשור כבר קיים מחזירים אותו ולא יוצרים כפול
    public async Task<ThreadDto> AddAsync(ThreadPostDto dto)
    {
        if (await _customers.GetByIdAsync(dto.CustomerId) == null)
            throw new BusinessRuleException("הלקוח לא נמצא.");

        MessageThread thread;
        if (dto.AdId == null)
        {
            thread = await _threads.GetOrCreateGeneralThreadAsync(dto.CustomerId);
        }
        else
        {
            var ad = await _ads.GetByIdAsync(dto.AdId.Value);
            if (ad == null || ad.CustomerId != dto.CustomerId)
                throw new BusinessRuleException("המודעה לא נמצאה אצל הלקוח.");

            thread = await _threads.GetByAdIdAsync(ad.AdId)
                     ?? await _threads.CreateAdThreadAsync(dto.CustomerId, ad.AdId);
        }

        var full = await _threads.GetByIdAsync(thread.ThreadId);
        return _mapper.Map<ThreadDto>(full);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _threads.DeleteAsync(id);
}