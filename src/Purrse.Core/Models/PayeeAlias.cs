namespace Purrse.Core.Models;

public class PayeeAlias
{
    public Guid Id { get; set; }
    public Guid PayeeId { get; set; }
    public string Alias { get; set; } = string.Empty;

    public Payee Payee { get; set; } = null!;
}
