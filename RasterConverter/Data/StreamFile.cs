namespace RasterConverter.Data;

/// <summary>
/// </summary>
/// <remarks>
/// </remarks>
/// <param name="stream"></param>
public class StreamFile(Stream stream)
{
    /// <summary>
    /// </summary>
    public string Name { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// 
    /// </summary>
    public Stream Stream { get; } = stream;

    /// <summary>
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="name"></param>
    public StreamFile(Stream stream, string name)
        : this(stream)
    {
        Name = name;
    }

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public override string ToString() => $"{Name}";
}