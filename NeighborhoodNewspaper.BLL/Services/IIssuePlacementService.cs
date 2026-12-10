using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IIssuePlacementService
{
    Task<IssuePlacementDto?> GetByIdAsync(int id);
    Task<List<IssuePlacementDto>> GetByIssueAsync(int issueId);
    Task<IssuePlacementDto?> AddAsync(IssuePlacementPostDto dto);
    Task<bool> UpdateManuallyAsync(int id, IssuePlacementUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
