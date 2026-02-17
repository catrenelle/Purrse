using Purrse.Plugins.Abstractions.Models;

namespace Purrse.Plugins.Abstractions;

public interface IFileParser : IPlugin
{
    IReadOnlyList<string> SupportedExtensions { get; }
    string FileTypeDescription { get; }
    bool CanParse(string fileName, Stream fileStream);
    Task<ParseResult> ParseAsync(Stream fileStream, string fileName);
}
