namespace Emails;

public sealed class EmailMessage
{
    public string? From { get; init; }
    public List<string> To { get; init; } = [];
    public List<string> Copy { get; set; } = [];
    public List<string> BlindCopy { get; init; } = [];
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
}
