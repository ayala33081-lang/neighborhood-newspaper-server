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

public class IssueService : IIssueService
{
    private const string Open = "פתוח";
    private const string Editing = "בעריכה";
    private const string Locked = "נעול";
    private const string Sent = "נשלח";

    private readonly IIssueRepository _repository;
    private readonly IMapper _mapper;

    public IssueService(IIssueRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IssueDto?> GetByIdAsync(int id)
    {
        var issue = await _repository.GetByIdAsync(id);
        return issue == null ? null : _mapper.Map<IssueDto>(issue);
    }

    public async Task<List<IssueDto>> GetAllAsync()
    {
        var issues = await _repository.GetAllAsync();
        return _mapper.Map<List<IssueDto>>(issues);
    }

    public async Task<IssueDto?> GetCurrentAsync()
    {
        var issue = await _repository.GetCurrentAsync();
        return issue == null ? null : _mapper.Map<IssueDto>(issue);
    }

    // גיליון חדש תמיד נפתח בסטטוס "פתוח".
    public async Task<IssueDto> AddAsync(IssuePostDto dto)
    {
        var issue = _mapper.Map<Issue>(dto);
        issue.Status = Open;
        var created = await _repository.AddAsync(issue);
        return _mapper.Map<IssueDto>(created);
    }

    // עדכון פרטים רגילים. הסטטוס לא משתנה כאן, אלא רק דרך ChangeStatusAsync.
    public async Task<bool> UpdateAsync(int id, IssueUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        existing.IssueNumber = dto.IssueNumber;
        existing.PublishDate = dto.PublishDate;
        existing.Deadline = dto.Deadline;
        existing.PageCount = dto.PageCount;
        existing.ReportFileId = dto.ReportFileId;
        existing.ReportSentAt = dto.ReportSentAt;
        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);

    // מעבר סטטוס מותר רק קדימה: פתוח, בעריכה, נעול, נשלח.
    public async Task<bool> ChangeStatusAsync(int id, string newStatus)
    {
        var issue = await _repository.GetByIdAsync(id);
        if (issue == null) return false;

        var allowed = (issue.Status, newStatus) switch
        {
            (Open, Editing) => true,
            (Editing, Locked) => true,
            (Locked, Sent) => true,
            _ => false
        };
        if (!allowed) return false;

        issue.Status = newStatus;
        return await _repository.UpdateAsync(issue);
    }

    // true = מספר העמודים כפולה של 12. null = הגיליון לא נמצא.
    public async Task<bool?> IsPageCountValidAsync(int id)
    {
        var issue = await _repository.GetByIdAsync(id);
        if (issue == null) return null;
        return issue.PageCount > 0 && issue.PageCount % 12 == 0;
    }
}
