namespace UnitConversionService.Core;

/// <summary>
/// Unsupported Category Exception
/// </summary>
public class UnsupportedCategoryException : Exception
{
    /// <summary>
    /// Unsupported Category Exception
    /// </summary>
    /// <param name="category"></param>
    public UnsupportedCategoryException(string category)
        : base($"Unsupported conversion category '{category}'.")
    {
    }
}
