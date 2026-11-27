using PaintCatalogue_WebAPI.Dtos.Paint;

namespace PaintCatalogue_WebAPI.Services.Contracts;

public record ServiceResult<T>(bool IsSuccess, T? Data = default, string? ErrorMessage = null, int? StatusCode = null);

public interface IGenericService<TOutDto, TInDto> 
    where TOutDto : class 
    where TInDto : class
{
    Task<IEnumerable<TOutDto>> GetAllAsync();
    Task<TOutDto?> GetByIdAsync(int id);
    Task<ServiceResult<TOutDto>> CreateAsync(TInDto dto);
    Task<ServiceResult<TOutDto>> UpdateAsync(int id, TInDto dto);
    Task<ServiceResult<bool>> DeleteAsync(int id);
    Task<ServiceResult<bool>> DeleteAllAsync();
}