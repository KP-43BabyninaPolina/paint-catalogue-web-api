using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;
using PaintCatalogue_WebAPI.Extensions;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Utils;

namespace PaintCatalogue_WebAPI.Services;

public class PaintService : IPaintService
{
    private readonly IPaintRepository _paints;
    private readonly IBrandRepository _brands;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;
    private readonly ILogger<PaintService> _logger;
    private readonly CacheOptions _cacheOptions;

    public PaintService(
        IPaintRepository paints,
        IBrandRepository brands,
        IMapper mapper,
        IDistributedCache cache,
        ILogger<PaintService> logger,
        IOptionsSnapshot<CacheOptions> cacheOptions)
    {
        _paints = paints;
        _brands = brands;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
        _cacheOptions = cacheOptions.Value;
    }

    public async Task<IEnumerable<PaintOutputDto>> GetAllAsync()
    {
        var cached = await _cache.GetRecordAsync<List<PaintOutputDto>>(CacheKeys.AllPaints);
        if (cached is not null)
        {
            _logger.LogCacheHit(CacheKeys.AllPaints);
            return cached;
        }

        _logger.LogCacheMiss(CacheKeys.AllPaints);

        var result = await _paints.GetAll()
            .ProjectTo<PaintOutputDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        await _cache.SetRecordAsync(
            CacheKeys.AllPaints,
            result,
            _cacheOptions.Paints.ToDistributedCacheOptions());
        
        return result;
    }

    public async Task<PaintOutputDto?> GetByIdAsync(int id)
    {
        var key = CacheKeys.Paint(id);
        var cached = await _cache.GetRecordAsync<PaintOutputDto>(key);
        if (cached is not null)
        {
            _logger.LogCacheHit(key);
            return cached;
        }

        _logger.LogCacheMiss(key);

        var paint = await _paints.FindAsync(id);
        if (paint is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);
            return null;
        }

        var dto = _mapper.Map<PaintOutputDto>(paint);
        await _cache.SetRecordAsync(
            key,
            dto,
            _cacheOptions.Paints.ToDistributedCacheOptions());
        
        return dto;
    }

    public async Task<ServiceResult<PaintOutputDto>> CreateAsync(PaintCreateDto dto)
    {
        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            var errorMessage = ErrorMessages.BrandDoesNotExistForPaint(dto.BrandId);
            _logger.LogBusinessConflict(nameof(Brand), dto.BrandId, errorMessage);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var entity = _mapper.Map<Paint>(dto);
        entity.Brand = brand;

        await _paints.AddAsync(entity);
        _logger.LogEntityCreated(nameof(Paint), entity.Id);

        await _cache.RemoveAsync(CacheKeys.AllPaints);
        await _cache.RemoveAsync(CacheKeys.PaintsByBrand(dto.BrandId));
        _logger.LogCacheInvalidated(CacheKeys.AllPaints);
        _logger.LogCacheInvalidated(CacheKeys.PaintsByBrand(dto.BrandId));

        var output = _mapper.Map<PaintOutputDto>(entity);
        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<PaintOutputDto>> UpdateAsync(int id, PaintCreateDto dto)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: ErrorMessages.PaintNotFound(id),
                StatusCode: StatusCodes.Status404NotFound);
        }

        var brand = await _brands.FindAsync(dto.BrandId);
        if (brand is null)
        {
            var errorMessage = ErrorMessages.BrandDoesNotExistForPaint(dto.BrandId);
            _logger.LogBusinessConflict(nameof(Brand), dto.BrandId, errorMessage);

            return new ServiceResult<PaintOutputDto>(
                false,
                ErrorMessage: errorMessage,
                StatusCode: StatusCodes.Status400BadRequest);
        }

        var previousBrandId = existing.BrandId;

        _mapper.Map(dto, existing);
        existing.Brand = brand;

        await _paints.UpdateAsync(existing);
        _logger.LogEntityUpdated(nameof(Paint), id);

        await _cache.RemoveAsync(CacheKeys.AllPaints);
        await _cache.RemoveAsync(CacheKeys.PaintsByBrand(previousBrandId));
        if (previousBrandId != dto.BrandId)
        {
            await _cache.RemoveAsync(CacheKeys.PaintsByBrand(dto.BrandId));
        }

        _logger.LogCacheInvalidatedForEntity(nameof(Paint), id);

        var output = _mapper.Map<PaintOutputDto>(existing);
        await _cache.SetRecordAsync(
            CacheKeys.Paint(id),
            output,
            _cacheOptions.Paints.ToDistributedCacheOptions());

        return new ServiceResult<PaintOutputDto>(true, output);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var existing = await _paints.FindAsync(id);
        if (existing is null)
        {
            _logger.LogEntityNotFound(nameof(Paint), id);

            return new ServiceResult<bool>(false, StatusCode: StatusCodes.Status404NotFound);
        }

        var brandId = existing.BrandId;
        await _paints.DeleteAsync(existing);
        _logger.LogEntityDeleted(nameof(Paint), id);

        await _cache.RemoveAsync(CacheKeys.AllPaints);
        await _cache.RemoveAsync(CacheKeys.Paint(id));
        await _cache.RemoveAsync(CacheKeys.PaintsByBrand(brandId));

        _logger.LogCacheInvalidatedForEntity(nameof(Paint), id);

        return new ServiceResult<bool>(true, true);
    }

    public async Task<ServiceResult<bool>> DeleteAllAsync()
    {
        var paintKeys = await _paints.GetAll()
            .Select(p => new { p.Id, p.BrandId })
            .ToListAsync();

        await _paints.DeleteAllAsync();
        _logger.LogEntitiesDeletedAll(nameof(Paint), paintKeys.Count);

        await _cache.RemoveAsync(CacheKeys.AllPaints);
        foreach (var paintId in paintKeys.Select(p => p.Id))
        {
            await _cache.RemoveAsync(CacheKeys.Paint(paintId));
        }
        foreach (var brandId in paintKeys.Select(p => p.BrandId).Distinct())
        {
            await _cache.RemoveAsync(CacheKeys.PaintsByBrand(brandId));
        }

        _logger.LogCacheInvalidated(CacheKeys.AllPaints);

        return new ServiceResult<bool>(true, true);
    }
}