namespace PaintCatalogue_WebAPI.Utils;

public static class ErrorMessages
{
    public static string BrandNotFound(int id) => $"Brand with ID {id} is not found.";
    public static string PaintNotFound(int id) => $"Paint with ID {id} is not found.";

    public static string BrandDoesNotExistForPaint(int brandId) =>
        $"Brand with ID {brandId} is not found. Paint must belong to an existing brand.";

    public const string CannotDeleteBrandWithPaints = 
        "Cannot delete brand with paint records.";
    public const string CannotDeleteAllBrandsCatalogueNotEmpty = 
        "Cannot delete all brands when the paint catalogue is not empty.";
    public const string ReadOnlyModeEnabled =
        "The API is currently running in Viewer (read-only) mode. Create, update, and delete operations are forbidden.";
}