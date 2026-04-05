using ShortLinks.Application;

namespace ShortLinks.Api;

public static class ShortLinkEndpoints
{
    public static void MapShortLinkEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost(
            "/links",
            async (CreateLinkRequest request, ShortLinkAppService service, CancellationToken cancellationToken) =>
            {
                var result = await service.CreateAsync(request.TargetUrl, cancellationToken).ConfigureAwait(false);
                var location = $"/links/{result.Code}/stats";
                return Results.Created(location, new CreateLinkResponse(result.Code, result.ShortUrl));
            });

        routes.MapGet(
            "/links/{code}/stats",
            async (string code, ShortLinkAppService service, CancellationToken cancellationToken) =>
            {
                var stats = await service.GetStatsAsync(code, cancellationToken).ConfigureAwait(false);
                if (stats is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(
                    new LinkStatsResponse(stats.Code, stats.TargetUrl, stats.HitCount, stats.CreatedAtUtc));
            });

        routes.MapGet(
            "/{code:regex(^[A-Za-z0-9]{7,12}$)}",
            async (string code, ShortLinkAppService service, CancellationToken cancellationToken) =>
            {
                var target = await service.ResolveRedirectAndIncrementAsync(code, cancellationToken)
                    .ConfigureAwait(false);
                if (target is null)
                {
                    return Results.NotFound();
                }

                return Results.Redirect(target);
            });
    }
}

public sealed record CreateLinkRequest(string TargetUrl);

public sealed record CreateLinkResponse(string Code, string ShortUrl);

public sealed record LinkStatsResponse(string Code, string TargetUrl, long HitCount, DateTimeOffset CreatedAtUtc);
