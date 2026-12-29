using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
/// 
/// </summary>
/// <param name="InitialFile">  </param>
public record FileConvertResult(StreamFile InitialFile)
{
    /// <summary>
    /// 
    /// </summary>
    public List<StreamFile> ConvertedFiles { get; set; } = [];
}
