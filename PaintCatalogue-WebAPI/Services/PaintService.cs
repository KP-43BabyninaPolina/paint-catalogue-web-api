using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Storage.Contracts;
using PaintCatalogue_WebAPI.Extensions;

namespace PaintCatalogue_WebAPI.Services;

public class PaintService : IPaintService
{
    private const string AllPaintsCacheKey = "paints:all";
    private static string PaintCacheKey(int id) => $"paint:{id}";
    private static string BrandPaintsCacheKey(int brandId) => $"brand:{brandId}:paints";

    private readonly IPaintRepository _paints;
    private readonly IBrandRepository _brands;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;

    private static readonly DistributedCacheEntryOptions PaintCacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
        SlidingExpiration = TimeSpan.FromMinutes(2)
    };

    public PaintService(
        IPaintRepository paints,
        IBrandRepository brands,
        IMapper mapper,
        IDistributedCache cache)
    {
        _paints = paints;
        _brands = brands;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<IEnumerable<PaintOutputDto>> GetAllAsync()
    {
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(AllPaintsCacheKey);
        if (cached is not null) return cached;

        var result = await _paints.GetAll()
            .ProjectTo<PaintOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(AllPaintsCacheKey, result, PaintCacheOptions);
        return result;
    }

    public async Task<PaintOutputDto?> GetByIdAsync(int id)
    {
        var key = PaintCacheKey(id);
        var cached = await _cache.GetRecordAsync<PaintOutputDto>(key);
        if (cached is not null) return cached;

        var paint = await _paints.FindAsync(id);
        if (paint is null) return null;

        var dto = _mapper.Map<PaintOutputDto>(paint);
        await _cache.SetRecordAsync(key, dto, PaintCacheOptions);
        return dto;
    }

    public async Task<ServiceResult<PaintOutputDto>> CreateAsync(PaintCreateDto dto)
    {
        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: $"Brand with ID {dto.BrandId} is not found. Paint must belong to an existing brand.",
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var entity = _mapper.Map<Paint>(dto);
        entity.Brand = brand;

        await _paints.AddAsync(entity);

        await _cache.RemoveAsync(AllPaintsCacheKey);
        await _cache.RemoveAsync(BrandPaintsCacheKey(dto.BrandId));

        var output = _mapper.Map<PaintOutputDto>(entity);

        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<PaintOutputDto>> UpdateAsync(int id, PaintCreateDto dto)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: $"Paint with ID {id} is not found.",
                StatusCode: StatusCodes.Status404NotFound);
        }

        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: $"Brand with ID {dto.BrandId} is not found. Paint must belong to an existing brand.",
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var previousBrandId = existing.BrandId;

        _mapper.Map(dto, existing);
        existing.Brand = brand;

        await _paints.UpdateAsync(existing);

        await _cache.RemoveAsync(AllPaintsCacheKey);
        await _cache.RemoveAsync(BrandPaintsCacheKey(previousBrandId));
        if (previousBrandId != dto.BrandId)
        {
            await _cache.RemoveAsync(BrandPaintsCacheKey(dto.BrandId));
        }

        var output = _mapper.Map<PaintOutputDto>(existing);
        await _cache.SetRecordAsync(PaintCacheKey(id), output, PaintCacheOptions);

        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            return new ServiceResult<bool>(false, StatusCode: StatusCodes.Status404NotFound);
        }

        var brandId = existing.BrandId;
        await _paints.DeleteAsync(existing);

        await _cache.RemoveAsync(AllPaintsCacheKey);
        await _cache.RemoveAsync(PaintCacheKey(id));
        await _cache.RemoveAsync(BrandPaintsCacheKey(brandId));

        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        var paintKeys = await _paints.GetAll()
            .Select(p => new { p.Id, p.BrandId })
            .ToListAsync();

        await _paints.DeleteAllAsync();

        await _cache.RemoveAsync(AllPaintsCacheKey);
        foreach (var item in paintKeys)
        {
            await _cache.RemoveAsync(PaintCacheKey(item.Id));
            await _cache.RemoveAsync(BrandPaintsCacheKey(item.BrandId));
        }

        return new ServiceResult<bool>(true, true);
    }
}