using PaintCatalogue_WebAPI.DataModel.Entities;

namespace PaintCatalogue_WebAPI.Storage.Contracts;

public interface IPaintRepository : IGenericRepository<Paint, int>
{
    IQueryable<Paint> GetByBrandId(int brandId);
    Task<bool> AnyByBrandIdAsync(int brandId);
    Task<bool> AnyAsync();
}