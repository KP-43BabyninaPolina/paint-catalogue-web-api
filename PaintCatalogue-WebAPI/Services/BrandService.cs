using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Brand;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Extensions;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Utils;

namespace PaintCatalogue_WebAPI.Services;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _brands;
    private readonly IPaintRepository _paints;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;
    private readonly ILogger<BrandService> _logger;
    private readonly CacheOptions _cacheOptions;

    public BrandService(
        IBrandRepository brands,
        IPaintRepository paints,
        IMapper mapper,
        IDistributedCache cache,
        ILogger<BrandService> logger,
        IOptionsSnapshot<CacheOptions> cacheOptions)
    {
        _brands = brands;
        _paints = paints;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
        _cacheOptions = cacheOptions.Value;
    }

    public async Task<IEnumerable<BrandOutputDto>> GetAllAsync()
    {
        var cached = await _cache.GetRecordAsync<List<BrandOutputDto>>(CacheKeys.AllBrands);
        if (cached is not null)
        {
            _logger.LogCacheHit(CacheKeys.AllBrands);
            return cached;
        }

        _logger.LogCacheMiss(CacheKeys.AllBrands);

        var result = await _brands.GetAll()
            .ProjectTo<BrandOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(
            CacheKeys.AllBrands,
            result,
            _cacheOptions.Brands.ToDistributedCacheOptions());
        
        return result;
    }

    public async Task<BrandOutputDto?> GetByIdAsync(int id)
    {
        var key = CacheKeys.Brand(id);
        var cached = await _cache.GetRecordAsync<BrandOutputDto>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return cached;
        }

        _logger.LogCacheMiss(key);

        var brand = await _brands.FindAsync(id);
        if (brand is null)
        {
            _logger.LogEntityNotFound(nameof(Brand), id);
            return null;
        }

        var dto = _mapper.Map<BrandOutputDto>(brand);
        await _cache.SetRecordAsync(
            key,
            dto,
            _cacheOptions.Brands.ToDistributedCacheOptions());
        
        return dto;
    }

    public async Task<ServiceResult<IEnumerable<PaintOutputDto>>> GetPaintsByBrandIdAsync(int id)
    {
        var key = CacheKeys.PaintsByBrand(id);
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return new ServiceResult<IEnumerable<PaintOutputDto>>(true, cached);
        }

        _logger.LogCacheMiss(key);

        if (await _brands.FindAsync(id) is null)
        {
            _logger.LogEntityNotFound(nameof(Brand), id);

            return new ServiceResult<IEnumerable<PaintOutputDto>>(
                false,
                ErrorMessage: ErrorMessages.BrandNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var dtos = await _paints.GetByBrandId(id)
            .ProjectTo<PaintOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(
            key,
            dtos,
            _cacheOptions.BrandPaints.ToDistributedCacheOptions());
        
        return new ServiceResult<IEnumerable<PaintOutputDto>>(true, dtos);
    }

    public async Task<ServiceResult<BrandOutputDto>> CreateAsync(BrandCreateDto dto)
    {
        var entity = _mapper.Map<Brand>(dto);
        await _brands.AddAsync(entity);

        _logger.LogEntityCreated(nameof(Brand), entity.Id);

        await _cache.RemoveAsync(CacheKeys.AllBrands);
        _logger.LogCacheInvalidated(CacheKeys.AllBrands);

        var output = _mapper.Map<BrandOutputDto>(entity);
        return new ServiceResult<BrandOutputDto>(true, output);
    }

    public async Task<ServiceResult<BrandOutputDto>> UpdateAsync(int id, BrandCreateDto dto)
    {
        var existing = await _brands.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Brand), id);

            return new ServiceResult<BrandOutputDto>(
                false,
                ErrorMessage: ErrorMessages.BrandNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var nameChanged = !string.Equals(existing.Name, dto.Name, StringComparison.Ordinal);

        _mapper.Map(dto, existing);
        await _brands.UpdateAsync(existing);

        _logger.LogEntityUpdated(nameof(Brand), id);

        await RemoveBrandRelatedCacheAsync(id, invalidatePaints: nameChanged);

        var output = _mapper.Map<BrandOutputDto>(existing);
        await _cache.SetRecordAsync(
            CacheKeys.Brand(id),
            output,
            _cacheOptions.Brands.ToDistributedCacheOptions());

        return new ServiceResult<BrandOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _brands.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Brand), id);

            return new ServiceResult<bool>(false, StatusCode: StatusCodes.Status404NotFound);
        }

        if (await _paints.AnyByBrandIdAsync(id))
        {
            _logger.LogBusinessConflict(nameof(Brand), id, ErrorMessages.CannotDeleteBrandWithPaints);

            return new ServiceResult<bool>(
                false,
                ErrorMessage: ErrorMessages.CannotDeleteBrandWithPaints,
                StatusCode: StatusCodes.Status409Conflict);
        }

        await _brands.DeleteAsync(existing);
        _logger.LogEntityDeleted(nameof(Brand), id);

        await RemoveBrandRelatedCacheAsync(id);

        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        if (await _paints.AnyAsync())
        {
            _logger.LogBusinessConflictGlobal(ErrorMessages.CannotDeleteAllBrandsCatalogueNotEmpty);

            return new ServiceResult<bool>(
                false,
                ErrorMessage: ErrorMessages.CannotDeleteAllBrandsCatalogueNotEmpty,
                StatusCode: StatusCodes.Status409Conflict);
        }

        var existingBrandIds = await _brands.GetAll().Select(b => b.Id).ToListAsync();

        await _brands.DeleteAllAsync();
        _logger.LogEntitiesDeletedAll(nameof(Brand), existingBrandIds.Count);

        await _cache.RemoveAsync(CacheKeys.AllBrands);
        foreach (var id in existingBrandIds)
        {
            await _cache.RemoveAsync(CacheKeys.Brand(id));
            await _cache.RemoveAsync(CacheKeys.PaintsByBrand(id));
        }

        _logger.LogCacheInvalidated(CacheKeys.AllBrands);

        return new ServiceResult<bool>(true, true);
    }

    private async Task RemoveBrandRelatedCacheAsync(int brandId, bool invalidatePaints = false)
    {
        await _cache.RemoveAsync(CacheKeys.AllBrands);
        await _cache.RemoveAsync(CacheKeys.Brand(brandId));

        if (invalidatePaints)
        {
            var paintIds = await _paints.GetByBrandId(brandId)
                .Select(p => p.Id)
                .ToListAsync();

            await _cache.RemoveAsync(CacheKeys.PaintsByBrand(brandId));
            await _cache.RemoveAsync(CacheKeys.AllPaints);

            foreach (var paintId in paintIds)
            {
                await _cache.RemoveAsync(CacheKeys.Paint(paintId));
            }
        }

        _logger.LogCacheInvalidatedForEntity(nameof(Brand), brandId);
    }
}