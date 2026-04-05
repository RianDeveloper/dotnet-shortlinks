namespace ShortLinks.Domain;

public sealed class ShortLink
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string TargetUrl { get; set; } = string.Empty;

    public long HitCount { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
