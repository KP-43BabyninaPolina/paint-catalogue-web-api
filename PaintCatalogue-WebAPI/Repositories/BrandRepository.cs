using PaintCatalogue_WebAPI.DataModel;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Repositories.Contracts;

namespace PaintCatalogue_WebAPI.Repositories;

internal class BrandRepository : GenericRepository<Brand, int>, IBrandRepository
{
    public BrandRepository(DataModelContext context) : base(context)
    {
    }
}