using Microsoft.Extensions.Options;

namespace PaintCatalogue_WebAPI.Options.Validators;

public class CatalogueAccessOptionsValidator : IValidateOptions<CatalogueAccessOptions>
{
    public ValidateOptionsResult Validate(string? name, CatalogueAccessOptions options)
    {
        if (!Enum.IsDefined(options.Mode))
        {
            return ValidateOptionsResult.Fail(
                $"Invalid {CatalogueAccessOptions.SectionName}:Mode value '{options.Mode}'. Allowed values: Viewer, Editor.");
        }

        return ValidateOptionsResult.Success;
    }
}