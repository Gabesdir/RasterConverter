using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
/// </summary>
public class XPdfConverter : IFileConverter
{

    /// <summary>
    /// </summary>
    /// <param name="file"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<FileConvertResult> ConvertAsync(StreamFile file, CancellationToken token)
    {
        throw new NotImplementedException("PDF not supported yet");
    }
}