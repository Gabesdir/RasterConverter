using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
///
/// </summary>
public interface IFileConverter
{
    /// <summary>
    /// </summary>
    /// <param name="file"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<FileConvertResult> ConvertAsync(StreamFile file, CancellationToken cancellationToken);
}