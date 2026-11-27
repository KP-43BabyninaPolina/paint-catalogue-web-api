using Microsoft.AspNetCore.Mvc;
using PaintCatalogue_WebAPI.Dtos.Brand;
using PaintCatalogue_WebAPI.Dtos.Paint;
using PaintCatalogue_WebAPI.Services.Contracts;

namespace PaintCatalogue_WebAPI.Controllers;

[ApiController]
[Route("api/brands")]
[Produces("application/json")]
public class BrandController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    /// <summary>
    /// Returns a list of all brands in the catalogue.
    /// </summary>
    /// <response code="200">All brands (or an empty array) are returned successfully.</response>
    [HttpGet(Name = "GetAllBrands")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BrandOutputDto>>> Get()
    {
        var result = await _brandService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a specific brand by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the brand.</param>
    /// <returns>The requested brand.</returns>
    /// <response code="200">Requested brand is returned successfully.</response>
    /// <response code="404">If the brand with the specified ID is not found.</response>
    [HttpGet("{id:int:min(1)}", Name = "GetBrandById")]
    [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
    public async Task<ActionResult<BrandOutputDto>> Get(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);
        if (brand is null) return NotFound();

        return Ok(brand);
    }

    /// <summary>
    /// Retrieves a list of paints associated with the specified brand.
    /// </summary>
    /// <param name="id">The unique identifier of the brand.</param>
    /// <returns>A collection of paints of this brand.</returns>
    /// <response code="200">All paints of requested brand (or an empty list) are returned successfully.</response>
    /// <response code="404">If the brand with the specified ID does not exist in the catalogue.</response>
    [HttpGet("{id:int:min(1)}/paints", Name = "GetAllPaintsByBrandId")]
    [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Get))]
    public async Task<ActionResult<IEnumerable<PaintOutputDto>>> GetPaints(int id)
    {
        var result = await _brandService.GetPaintsByBrandIdAsync(id);
        if (!result.IsSuccess)
        {
            return NotFound(new { Error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Creates a new brand and adds it to the catalogue.
    /// </summary>
    /// <param name="newBrandDto">The brand object containing details like name and country.</param>
    /// <returns>The newly created brand along with its generated ID.</returns>
    /// <response code="201">New brand is created successfully.</response>
    /// <response code="400">If the provided brand data is invalid.</response>
    [HttpPost(Name = "CreateBrand")]
    [ApiConventionMethod(typeof(DefaultApiConventions), nameof(DefaultApiConventions.Post))]
    public async Task<ActionResult<BrandOutputDto>> Create([FromBody] BrandCreateDto newBrandDto)
    {
        var result = await _brandService.CreateAsync(newBrandDto);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Updates an existing brand's details.
    /// </summary>
    /// <param name="id">The unique identifier of the brand to update.</param>
    /// <param name="updatedBrandDto">The updated brand data.</param>
    /// <returns>The updated brand.</returns>
    /// <response code="200">The brand is updated successfully.</response>
    /// <response code="400">If the provided brand data is invalid.</response>
    /// <response code="404">If the brand with the specified ID is not found.</response>
    [HttpPut("{id:int:min(1)}", Name = "UpdateBrandById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BrandOutputDto>> Update(int id, [FromBody] BrandCreateDto updatedBrandDto)
    {
        var result = await _brandService.UpdateAsync(id, updatedBrandDto);
        if (!result.IsSuccess)
        {
            return NotFound(new { Error = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Deletes a specific brand. Only allowed if the brand has no associated paints.
    /// </summary>
    /// <param name="id">The unique identifier of the brand to delete.</param>
    /// <response code="204">The brand is successfully deleted.</response>
    /// <response code="404">If the brand with the specified ID was not found.</response>
    /// <response code="409">If the brand cannot be deleted because it has paints linked to it.</response>
    [HttpDelete("{id:int:min(1)}", Name = "DeleteBrandById")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _brandService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status409Conflict
                ? Conflict(new { Error = result.ErrorMessage })
                : NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes all brands from the catalogue. Only allowed if there are no paints in the catalogue.
    /// </summary>
    /// <response code="204">All brands are successfully deleted.</response>
    /// <response code="409">If all brands cannot be deleted because of the present paints.</response>
    [HttpDelete(Name = "DeleteAllBrands")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAll()
    {
        var result = await _brandService.DeleteAllAsync();
        if (!result.IsSuccess)
        {
            return Conflict(new { Error = result.ErrorMessage });
        }

        return NoContent();
    }
}