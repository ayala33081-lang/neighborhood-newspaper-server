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

public class BillingDocumentService : IBillingDocumentService
{
    private readonly IBillingDocumentRepository _repository;
    private readonly IBillingLineRepository _lineRepository;
    private readonly IMapper _mapper;

    public BillingDocumentService(
        IBillingDocumentRepository repository,
        IBillingLineRepository lineRepository,
        IMapper mapper)
    {
        _repository = repository;
        _lineRepository = lineRepository;
        _mapper = mapper;
    }

    public async Task<BillingDocumentDto?> GetByIdAsync(int id)
    {
        var document = await _repository.GetByIdAsync(id);
        return document == null ? null : _mapper.Map<BillingDocumentDto>(document);
    }

    public async Task<List<BillingDocumentDto>> GetAllAsync()
    {
        var documents = await _repository.GetAllAsync();
        return _mapper.Map<List<BillingDocumentDto>>(documents);
    }

    public async Task<List<BillingDocumentDto>> GetByCustomerAsync(int customerId)
    {
        var documents = await _repository.GetByCustomerAsync(customerId);
        return _mapper.Map<List<BillingDocumentDto>>(documents);
    }

    public async Task<List<BillingDocumentDto>> GetByIssueAsync(int issueId)
    {
        var documents = await _repository.GetByIssueAsync(issueId);
        return _mapper.Map<List<BillingDocumentDto>>(documents);
    }

    // הסכום מתחיל ב-0 ומחושב משורות החיוב. תאריך היצירה נקבע כאן.
    public async Task<BillingDocumentDto> AddAsync(BillingDocumentPostDto dto)
    {
        var document = _mapper.Map<BillingDocument>(dto);
        document.TotalAmount = 0;
        document.CreatedAt = DateTime.UtcNow;
        var created = await _repository.AddAsync(document);
        return _mapper.Map<BillingDocumentDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, BillingDocumentUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        existing.TotalAmount = dto.TotalAmount;
        existing.FileId = dto.FileId;
        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);

    // מסכם את שורות החיוב של המסמך ושומר את הסכום במסמך.
    // מחזיר null אם המסמך לא נמצא.
    public async Task<decimal?> RecalculateTotalAsync(int id)
    {
        var document = await _repository.GetByIdAsync(id);
        if (document == null) return null;

        var lines = await _lineRepository.GetByDocumentAsync(id);
        document.TotalAmount = lines.Sum(l => l.Amount);
        await _repository.UpdateAsync(document);
        return document.TotalAmount;
    }
}
