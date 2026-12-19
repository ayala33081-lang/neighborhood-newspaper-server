using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class PriceRateService : IPriceRateService
{
    private readonly IPriceRateRepository _repository;
    private readonly IMapper _mapper;

    public PriceRateService(IPriceRateRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PriceRateDto?> GetByIdAsync(int id)
    {
        var rate = await _repository.GetByIdAsync(id);
        return rate == null ? null : _mapper.Map<PriceRateDto>(rate);
    }

    public async Task<List<PriceRateDto>> GetAllAsync()
    {
        var rates = await _repository.GetAllAsync();
        return _mapper.Map<List<PriceRateDto>>(rates);
    }

    // תעריף חדש = שורה חדשה עם EffectiveFrom עתידי. התעריף הישן לא נמחק ולא משתנה.
    public async Task<PriceRateDto> AddAsync(PriceRatePostDto dto)
    {
        var rate = _mapper.Map<PriceRate>(dto);
        var created = await _repository.AddAsync(rate);
        return _mapper.Map<PriceRateDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, PriceRateUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        // תעריף שכבר בתוקף לא משתנה, ואי אפשר להקדים תעריף לעבר
        var now = DateTime.UtcNow;
        if (existing.EffectiveFrom <= now || dto.EffectiveFrom <= now) return false;

        existing.CustomerType = dto.CustomerType;
        existing.Price = dto.Price;
        existing.EffectiveFrom = dto.EffectiveFrom;
        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);

    // מחזירה את המחיר לפי התעריף התקף בתאריך ההוצאה של הגיליון.
    // אם אין תעריף שחל עד התאריך הזה, מחזירה null.
    public async Task<decimal?> CalculatePriceAsync(int sizeId, int placementId, string customerType, DateTime issueDate)
    {
        var rates = await _repository.GetRatesAsync(sizeId, placementId, customerType);

        var validRate = rates
            .Where(r => r.EffectiveFrom <= issueDate)
            .OrderByDescending(r => r.EffectiveFrom)
            .FirstOrDefault();

        return validRate?.Price;
    }
}