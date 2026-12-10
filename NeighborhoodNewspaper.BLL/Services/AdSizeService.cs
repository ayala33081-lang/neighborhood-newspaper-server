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

public class AdSizeService : IAdSizeService
{
    private readonly IAdSizeRepository _repository;
    private readonly IMapper _mapper;

    public AdSizeService(IAdSizeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AdSizeDto?> GetByIdAsync(int id)
    {
        var size = await _repository.GetByIdAsync(id);
        return size == null ? null : _mapper.Map<AdSizeDto>(size);
    }

    public async Task<List<AdSizeDto>> GetAllAsync()
    {
        var sizes = await _repository.GetAllAsync();
        return _mapper.Map<List<AdSizeDto>>(sizes);
    }

    public async Task<AdSizeDto> AddAsync(AdSizePostDto dto)
    {
        var size = _mapper.Map<AdSize>(dto);
        var created = await _repository.AddAsync(size);
        return _mapper.Map<AdSizeDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, AdSizeUpdateDto dto)
    {
        var size = _mapper.Map<AdSize>(dto);
        size.SizeId = id;
        return await _repository.UpdateAsync(size);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}
