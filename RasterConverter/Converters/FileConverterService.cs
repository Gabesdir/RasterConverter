using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
/// 
/// </summary>
/// <param name="converterFactory"></param>
public class FileConverterService(IFileConverterFactory converterFactory)
{
    /// <summary>
    /// </summary>
    /// <param name="file"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<FileConvertResult> ConvertAsync(StreamFile file, CancellationToken cancellationToken)
    {
        Stack<StreamFile> files = new([file]);

        FileConvertResult result = new(file);

        while (files.TryPop(out StreamFile? current))
        {
            (IFileConverter? converter, FileKind kind) = converterFactory.GetConverter(current);

            if (kind == FileKind.Native)
            {
                // take as is
                result.ConvertedFiles.Add(current);
            }
            else if (kind == FileKind.Unsupported)
            {
                // do nothing
            }
            else if (kind == FileKind.Convertible && converter is not null)
            {
                // convert
                FileConvertResult converted = await converter.ConvertAsync(current, cancellationToken);

                if (converted.ConvertedFiles is { Count: > 0 })
                {
                    foreach (StreamFile convertedFile in converted.ConvertedFiles)
                    {
                        files.Push(convertedFile);
                    }
                }
            }
        }

        return result.ConvertedFiles.Count > 0
            ? result
            : throw new NotSupportedException($"Nothing converted from: [{file}]");
    }
}