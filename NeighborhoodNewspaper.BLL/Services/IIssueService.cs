using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IIssueService
{
    Task<IssueDto?> GetByIdAsync(int id);
    Task<List<IssueDto>> GetAllAsync();
    Task<IssueDto?> GetCurrentAsync();
    Task<IssueDto> AddAsync(IssuePostDto dto);
    Task<bool> UpdateAsync(int id, IssueUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ChangeStatusAsync(int id, string newStatus);
    Task<bool?> IsPageCountValidAsync(int id);
}