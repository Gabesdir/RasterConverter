using RasterConverter.Data;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.PixelFormats;

namespace RasterConverter.Converters;

/// <summary>
///     /
/// </summary>
/// <remarks>
/// </remarks>
/// <param name="logger"></param>
public class TiffConverterV4(ILogger<TiffConverterV4> logger) : IFileConverter
{
    private readonly ILogger logger = logger;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<FileConvertResult> ConvertAsync(StreamFile file, CancellationToken cancellationToken)
    {
        file.Stream.Seek(0, SeekOrigin.Begin);
        List<StreamFile> files = [];

        try
        {
            using Image<L8> image = await Image.LoadAsync<L8>(
                new DecoderOptions { SkipMetadata = true },
                file.Stream,
                cancellationToken
            );

            string baseName = Path.GetFileNameWithoutExtension(file.Name);

            for (int i = 0; i < image.Frames.Count; i++)
            {
                string fileName = $"{i}_{baseName}.png";

                if (image.Frames.Count == 1)
                {
                    files.Add(await SaveFrameAsPngAsync(image, fileName, cancellationToken));
                    continue;
                }

                using Image<L8> frame = image.Frames.CloneFrame(i);
                files.Add(await SaveFrameAsPngAsync(frame, fileName, cancellationToken));
            }

            return new FileConvertResult(file)
            {
                ConvertedFiles = files,
            };
        }
        catch (Exception e)
        {
            logger.LogError(e, "TIFF conversion failed for {File}", file.Name);

            throw;
        }
    }

    private static async Task<StreamFile> SaveFrameAsPngAsync(
        Image<L8> frame,
        string fileName,
        CancellationToken cancellationToken
    )
    {
        MemoryStream mem = new();
        try
        {
            await frame.SaveAsPngAsync(mem, cancellationToken);
        }
        catch
        {
            await mem.DisposeAsync();
            throw;
        }

        mem.Seek(0, SeekOrigin.Begin);
        return new StreamFile(mem, fileName);
    }
}