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

public class PlacementService : IPlacementService
{
    private readonly IPlacementRepository _repository;
    private readonly IMapper _mapper;

    public PlacementService(IPlacementRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PlacementDto?> GetByIdAsync(int id)
    {
        var placement = await _repository.GetByIdAsync(id);
        return placement == null ? null : _mapper.Map<PlacementDto>(placement);
    }

    public async Task<List<PlacementDto>> GetAllAsync()
    {
        var placements = await _repository.GetAllAsync();
        return _mapper.Map<List<PlacementDto>>(placements);
    }

    public async Task<List<PlacementDto>> GetSpecialAsync()
    {
        var placements = await _repository.GetSpecialAsync();
        return _mapper.Map<List<PlacementDto>>(placements);
    }

    public async Task<PlacementDto> AddAsync(PlacementPostDto dto)
    {
        var placement = _mapper.Map<Placement>(dto);
        var created = await _repository.AddAsync(placement);
        return _mapper.Map<PlacementDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, PlacementUpdateDto dto)
    {
        var placement = _mapper.Map<Placement>(dto);
        placement.PlacementId = id;
        return await _repository.UpdateAsync(placement);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}