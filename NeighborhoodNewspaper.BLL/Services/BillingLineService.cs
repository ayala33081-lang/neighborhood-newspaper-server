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

public class BillingLineService : IBillingLineService
{
    private readonly IBillingLineRepository _repository;
    private readonly IBillingDocumentRepository _documentRepository;
    private readonly IMapper _mapper;

    public BillingLineService(
        IBillingLineRepository repository,
        IBillingDocumentRepository documentRepository,
        IMapper mapper)
    {
        _repository = repository;
        _documentRepository = documentRepository;
        _mapper = mapper;
    }

    public async Task<BillingLineDto?> GetByIdAsync(int id)
    {
        var line = await _repository.GetByIdAsync(id);
        return line == null ? null : _mapper.Map<BillingLineDto>(line);
    }

    public async Task<List<BillingLineDto>> GetByDocumentAsync(int billingDocumentId)
    {
        var lines = await _repository.GetByDocumentAsync(billingDocumentId);
        return _mapper.Map<List<BillingLineDto>>(lines);
    }

    // מחזירה null אם מסמך החיוב לא קיים.
    // TODO: את Amount לקחת מ-ActualPrice של המודעה, אחרי שנראה את ה-Repository של Ads.
    public async Task<BillingLineDto?> AddAsync(BillingLinePostDto dto)
    {
        var document = await _documentRepository.GetByIdAsync(dto.BillingDocumentId);
        if (document == null) return null;

        var line = _mapper.Map<BillingLine>(dto);
        var created = await _repository.AddAsync(line);

        await RecalculateDocumentTotalAsync(dto.BillingDocumentId);
        return _mapper.Map<BillingLineDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, BillingLineUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        existing.Description = dto.Description;
        existing.Amount = dto.Amount;
        var updated = await _repository.UpdateAsync(existing);

        await RecalculateDocumentTotalAsync(existing.BillingDocumentId);
        return updated;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        var deleted = await _repository.DeleteAsync(id);
        await RecalculateDocumentTotalAsync(existing.BillingDocumentId);
        return deleted;
    }

    // הסכום במסמך החיוב תמיד שווה לסכום שורותיו.
    private async Task RecalculateDocumentTotalAsync(int billingDocumentId)
    {
        var document = await _documentRepository.GetByIdAsync(billingDocumentId);
        if (document == null) return;

        var lines = await _repository.GetByDocumentAsync(billingDocumentId);
        document.TotalAmount = lines.Sum(l => l.Amount);
        await _documentRepository.UpdateAsync(document);
    }
}