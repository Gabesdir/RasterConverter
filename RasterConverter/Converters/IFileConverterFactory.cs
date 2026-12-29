using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
/// </summary>
public interface IFileConverterFactory
{
    /// <summary>
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    (IFileConverter? Converter, FileKind Kind) GetConverter(StreamFile file);
}