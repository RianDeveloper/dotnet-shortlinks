using Microsoft.EntityFrameworkCore;
using ShortLinks.Domain;

namespace ShortLinks.Infrastructure;

public sealed class ShortLinkRepository : IShortLinkRepository
{
    private readonly ShortLinksDbContext _dbContext;

    public ShortLinkRepository(ShortLinksDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ShortLink?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return _dbContext.ShortLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        return _dbContext.ShortLinks.AnyAsync(x => x.Code == code, cancellationToken);
    }

    public async Task AddAsync(ShortLink link, CancellationToken cancellationToken = default)
    {
        await _dbContext.ShortLinks.AddAsync(link, cancellationToken).ConfigureAwait(false);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task IncrementHitsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.ShortLinks
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.HitCount, x => x.HitCount + 1), cancellationToken);
    }
}
