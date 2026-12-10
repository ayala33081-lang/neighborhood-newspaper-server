using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IPriceRateService
{
    Task<PriceRateDto?> GetByIdAsync(int id);
    Task<List<PriceRateDto>> GetAllAsync();
    Task<PriceRateDto> AddAsync(PriceRatePostDto dto);
    Task<bool> UpdateAsync(int id, PriceRateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<decimal?> CalculatePriceAsync(int sizeId, int placementId, string customerType, DateTime issueDate);
}
