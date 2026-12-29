using RasterConverter.Data;

namespace RasterConverter.Converters;

/// <summary>
/// 
/// </summary>
/// <param name="pdfConverter"></param>
/// <param name="tiffConverter"></param>
public class ConverterFactory(
    XPdfConverter pdfConverter,
    TiffConverterV4 tiffConverter) : IFileConverterFactory
{

    /// <summary>
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public (IFileConverter? Converter, FileKind Kind) GetConverter(StreamFile file)
    {
        // TODO: use MimeInspector
        string ext = Path.GetExtension(file.Name);

        if (string.IsNullOrEmpty(ext))
        {
            return (null, FileKind.Unsupported);
        }

        if (ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return (pdfConverter, FileKind.Convertible);
        }

        if (ext.Equals(".tiff", StringComparison.OrdinalIgnoreCase))
        {
            return (tiffConverter, FileKind.Convertible);
        }

        if (ext.Equals(".bmp", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".png", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".gif", StringComparison.OrdinalIgnoreCase))
        {
            return (null, FileKind.Native);
        }

        return (null, FileKind.Unsupported);
    }
}