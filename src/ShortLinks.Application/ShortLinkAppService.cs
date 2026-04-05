using Microsoft.Extensions.Options;
using ShortLinks.Domain;

namespace ShortLinks.Application;

public sealed class ShortLinkAppOptions
{
    public const string SectionName = "App";

    public string PublicBaseUrl { get; set; } = string.Empty;

    public int CodeLength { get; set; } = 8;

    public int MaxCreateAttempts { get; set; } = 12;
}

public sealed class ShortLinkAppService
{
    private readonly IShortLinkRepository _repository;
    private readonly ILinkCodeGenerator _codeGenerator;
    private readonly ShortLinkAppOptions _options;

    public ShortLinkAppService(
        IShortLinkRepository repository,
        ILinkCodeGenerator codeGenerator,
        IOptions<ShortLinkAppOptions> options)
    {
        _repository = repository;
        _codeGenerator = codeGenerator;
        _options = options.Value;
    }

    public async Task<CreateLinkResult> CreateAsync(string targetUrl, CancellationToken cancellationToken = default)
    {
        if (!TryNormalizeTargetUrl(targetUrl, out var normalized))
        {
            throw new InvalidTargetUrlException();
        }

        var baseUrl = NormalizeBaseUrl(_options.PublicBaseUrl);
        var length = Math.Clamp(_options.CodeLength, 7, 12);
        var maxAttempts = Math.Max(1, _options.MaxCreateAttempts);

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var code = _codeGenerator.GenerateCode(length);
            if (await _repository.CodeExistsAsync(code, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var entity = new ShortLink
            {
                Id = Guid.NewGuid(),
                Code = code,
                TargetUrl = normalized,
                HitCount = 0,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            await _repository.AddAsync(entity, cancellationToken).ConfigureAwait(false);
            await _repository.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            var shortUrl = CombineUrl(baseUrl, code);
            return new CreateLinkResult(code, shortUrl);
        }

        throw new ShortCodeGenerationFailedException();
    }

    public async Task<LinkStats?> GetStatsAsync(string code, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByCodeAsync(code, cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return null;
        }

        return new LinkStats(entity.Code, entity.TargetUrl, entity.HitCount, entity.CreatedAtUtc);
    }

    public async Task<string?> ResolveRedirectAndIncrementAsync(string code, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByCodeAsync(code, cancellationToken).ConfigureAwait(false);
        if (entity is null)
        {
            return null;
        }

        await _repository.IncrementHitsAsync(entity.Id, cancellationToken).ConfigureAwait(false);
        await _repository.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity.TargetUrl;
    }

    private static bool TryNormalizeTargetUrl(string raw, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var trimmed = raw.Trim();
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            return false;
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            return false;
        }

        normalized = uri.ToString();
        return true;
    }

    private static string NormalizeBaseUrl(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return string.Empty;
        }

        var trimmed = raw.TrimEnd('/');
        return trimmed;
    }

    private static string CombineUrl(string baseUrl, string code)
    {
        if (string.IsNullOrEmpty(baseUrl))
        {
            return $"/{code}";
        }

        return $"{baseUrl}/{code}";
    }
}

public sealed record CreateLinkResult(string Code, string ShortUrl);

public sealed record LinkStats(string Code, string TargetUrl, long HitCount, DateTimeOffset CreatedAtUtc);

public sealed class InvalidTargetUrlException : Exception;

public sealed class ShortCodeGenerationFailedException : Exception;
