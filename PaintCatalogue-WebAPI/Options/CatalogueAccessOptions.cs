namespace PaintCatalogue_WebAPI.Options;

public enum AccessMode
{
    Viewer, 
    Editor
}

public class CatalogueAccessOptions
{
    public const string SectionName = "CatalogueAccess";

    public AccessMode Mode { get; set; } = AccessMode.Editor;
}