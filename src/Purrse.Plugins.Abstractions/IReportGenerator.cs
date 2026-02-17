namespace Purrse.Plugins.Abstractions;

public interface IReportGenerator : IPlugin
{
    string ReportName { get; }
    string ReportDescription { get; }
    Task<ReportResult> GenerateAsync(ReportParameters parameters);
}

public class ReportParameters
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<Guid> AccountIds { get; set; } = new();
    public Dictionary<string, string> CustomParameters { get; set; } = new();
}

public class ReportResult
{
    public string ContentType { get; set; } = "application/json";
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = "report";
}
