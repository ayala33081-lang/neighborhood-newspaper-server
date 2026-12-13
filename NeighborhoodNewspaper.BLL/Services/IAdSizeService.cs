using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IAdSizeService
{
    Task<AdSizeDto?> GetByIdAsync(int id);
    Task<List<AdSizeDto>> GetAllAsync();
    Task<AdSizeDto> AddAsync(AdSizePostDto dto);
    Task<bool> UpdateAsync(int id, AdSizeUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
