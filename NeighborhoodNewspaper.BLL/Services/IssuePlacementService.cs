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

public class IssuePlacementService : IIssuePlacementService
{
    private const string Locked = "נעול";
    private const string Sent = "נשלח";

    private readonly IIssuePlacementRepository _repository;
    private readonly IIssueRepository _issueRepository;
    private readonly IMapper _mapper;

    public IssuePlacementService(
        IIssuePlacementRepository repository,
        IIssueRepository issueRepository,
        IMapper mapper)
    {
        _repository = repository;
        _issueRepository = issueRepository;
        _mapper = mapper;
    }

    public async Task<IssuePlacementDto?> GetByIdAsync(int id)
    {
        var placement = await _repository.GetByIdAsync(id);
        return placement == null ? null : _mapper.Map<IssuePlacementDto>(placement);
    }

    public async Task<List<IssuePlacementDto>> GetByIssueAsync(int issueId)
    {
        var placements = await _repository.GetByIssueAsync(issueId);
        return _mapper.Map<List<IssuePlacementDto>>(placements);
    }

    // אי אפשר לשבץ בגיליון שלא קיים או שכבר נעול או נשלח.
    public async Task<IssuePlacementDto?> AddAsync(IssuePlacementPostDto dto)
    {
        if (!await IsIssueEditableAsync(dto.IssueId)) return null;

        var placement = _mapper.Map<IssuePlacement>(dto);
        var created = await _repository.AddAsync(placement);
        return _mapper.Map<IssuePlacementDto>(created);
    }

    // שינוי ידני של המנהלת: משנה עמוד ומיקום, ומסמן IsManual.
    public async Task<bool> UpdateManuallyAsync(int id, IssuePlacementUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        if (!await IsIssueEditableAsync(existing.IssueId)) return false;

        existing.PageNumber = dto.PageNumber;
        existing.PositionOnPage = dto.PositionOnPage;
        existing.IsManual = true;
        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        if (!await IsIssueEditableAsync(existing.IssueId)) return false;

        return await _repository.DeleteAsync(id);
    }

    private async Task<bool> IsIssueEditableAsync(int issueId)
    {
        var issue = await _issueRepository.GetByIdAsync(issueId);
        return issue != null && issue.Status != Locked && issue.Status != Sent;
    }
}