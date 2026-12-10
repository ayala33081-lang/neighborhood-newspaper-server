using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IPlacementService
{
    Task<PlacementDto?> GetByIdAsync(int id);
    Task<List<PlacementDto>> GetAllAsync();
    Task<List<PlacementDto>> GetSpecialAsync();
    Task<PlacementDto> AddAsync(PlacementPostDto dto);
    Task<bool> UpdateAsync(int id, PlacementUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
