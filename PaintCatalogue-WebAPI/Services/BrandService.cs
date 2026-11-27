using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Brand;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Storage.Contracts;
using PaintCatalogue_WebAPI.Extensions;

namespace PaintCatalogue_WebAPI.Services;

public class BrandService : IBrandService
{
    private const string AllBrandsCacheKey = "brands:all";
    private const string AllPaintsCacheKey = "paints:all";
    private static string BrandCacheKey(int id) => $"brand:{id}";
    private static string BrandPaintsCacheKey(int brandId) => $"brand:{brandId}:paints";

    private readonly IBrandRepository _brands;
    private readonly IPaintRepository _paints;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;

    private static readonly DistributedCacheEntryOptions BrandCacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
        SlidingExpiration = TimeSpan.FromMinutes(3)
    };

    private static readonly DistributedCacheEntryOptions BrandPaintsCacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
        SlidingExpiration = TimeSpan.FromMinutes(2)
    };

    public BrandService(
        IBrandRepository brands,
        IPaintRepository paints,
        IMapper mapper,
        IDistributedCache cache)
    {
        _brands = brands;
        _paints = paints;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<IEnumerable<BrandOutputDto>> GetAllAsync()
    {
        var cached = await _cache.GetRecordAsync<List<BrandOutputDto>>(AllBrandsCacheKey);
        if (cached is not null) return cached;

        var result = await _brands.GetAll()
            .ProjectTo<BrandOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(AllBrandsCacheKey, result, BrandCacheOptions);
        return result;
    }

    public async Task<BrandOutputDto?> GetByIdAsync(int id)
    {
        var key = BrandCacheKey(id);
        var cached = await _cache.GetRecordAsync<BrandOutputDto>(key);
        if (cached is not null) return cached;

        var brand = await _brands.FindAsync(id);
        if (brand is null) return null;

        var dto = _mapper.Map<BrandOutputDto>(brand);
        await _cache.SetRecordAsync(key, dto, BrandCacheOptions);
        return dto;
    }

    public async Task<ServiceResult<IEnumerable<PaintOutputDto>>> GetPaintsByBrandIdAsync(int id)
    {
        var key = BrandPaintsCacheKey(id);
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(key);
        if (cached is not null) return new ServiceResult<IEnumerable<PaintOutputDto>>(true, cached);
        
        if (await _brands.FindAsync(id) is null)
        {
            return new ServiceResult<IEnumerable<PaintOutputDto>>(
                false, ErrorMessage: $"Brand with ID {id} is not found.", 
                StatusCode: StatusCodes.Status404NotFound);
        }

        var dtos = await _paints.GetByBrandId(id)
            .ProjectTo<PaintOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(key, dtos, BrandPaintsCacheOptions);
        return new ServiceResult<IEnumerable<PaintOutputDto>>(true, dtos);
    }

    public async Task<ServiceResult<BrandOutputDto>> CreateAsync(BrandCreateDto dto)
    {
        var entity = _mapper.Map<Brand>(dto);
        await _brands.AddAsync(entity);

        await _cache.RemoveAsync(AllBrandsCacheKey);

        var output = _mapper.Map<BrandOutputDto>(entity);

        return new ServiceResult<BrandOutputDto>(true, output);
    }

    public async Task<ServiceResult<BrandOutputDto>> UpdateAsync(int id, BrandCreateDto dto)
    {
        var existing = await _brands.FindAsync(id);
        if (existing is null)
        {
            return new ServiceResult<BrandOutputDto>(
                false,
                ErrorMessage: $"Brand with ID {id} is not found.",
                StatusCode: StatusCodes.Status404NotFound);
        }

        _mapper.Map(dto, existing);
        await _brands.UpdateAsync(existing);

        await RemoveBrandRelatedCacheAsync(id);

        var output = _mapper.Map<BrandOutputDto>(existing);
        await _cache.SetRecordAsync(BrandCacheKey(id), output, BrandCacheOptions);

        return new ServiceResult<BrandOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _brands.FindAsync(id);
        if (existing is null) return new ServiceResult<bool>(false, StatusCode: StatusCodes.Status404NotFound);

        if (await _paints.AnyByBrandIdAsync(id))
        {
            return new ServiceResult<bool>(
                false, ErrorMessage: "Cannot delete brand with paint records.", 
                StatusCode: StatusCodes.Status409Conflict);
        }

        await _brands.DeleteAsync(existing);
        await RemoveBrandRelatedCacheAsync(id);
        
        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        if (await _paints.AnyAsync())
        {
            return new ServiceResult<bool>(
                false,
                ErrorMessage: "Cannot delete all brands: the paint catalogue is not empty.",
                StatusCode: StatusCodes.Status409Conflict);
        }

        var existingBrandIds = await _brands.GetAll()
            .Select(b => b.Id)
            .ToListAsync();

        await _brands.DeleteAllAsync();

        await _cache.RemoveAsync(AllBrandsCacheKey);
        foreach (var id in existingBrandIds)
        {
            await _cache.RemoveAsync(BrandCacheKey(id));
            await _cache.RemoveAsync(BrandPaintsCacheKey(id));
        }

        return new ServiceResult<bool>(true, true);
    }

    private async Task RemoveBrandRelatedCacheAsync(int brandId)
    {
        await _cache.RemoveAsync(AllBrandsCacheKey);
        await _cache.RemoveAsync(BrandCacheKey(brandId));
        await _cache.RemoveAsync(BrandPaintsCacheKey(brandId));
        await _cache.RemoveAsync(AllPaintsCacheKey);
    }
    
}