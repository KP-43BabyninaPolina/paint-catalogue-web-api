using PaintCatalogue_WebAPI.Dtos.Brand;
using PaintCatalogue_WebAPI.Dtos.Paint;

namespace PaintCatalogue_WebAPI.Services.Contracts;

public interface IBrandService : IGenericService<BrandOutputDto, BrandCreateDto>
{
    Task<ServiceResult<IEnumerable<PaintOutputDto>>> GetPaintsByBrandIdAsync(int id);
}