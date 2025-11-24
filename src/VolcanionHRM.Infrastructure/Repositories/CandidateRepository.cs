using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class CandidateRepository : Repository<Candidate>, ICandidateRepository
{
    public CandidateRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Candidate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Interviews)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Candidate?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<Candidate>> GetByStatusAsync(CandidateStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(c => c.Status == status)
            .OrderByDescending(c => c.ApplicationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Candidate>> GetByRecruiterAsync(Guid recruiterId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(c => c.AssignedRecruiter == recruiterId)
            .OrderByDescending(c => c.ApplicationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Candidate>> GetByJobPositionAsync(Guid jobPositionId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(c => c.JobPositionId == jobPositionId)
            .OrderByDescending(c => c.ApplicationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Candidate> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search = null,
        CandidateStatus? status = null,
        Guid? jobPositionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(c =>
                c.FullName.Contains(search) ||
                c.Email.Contains(search) ||
                (c.PhoneNumber != null && c.PhoneNumber.Contains(search)) ||
                (c.AppliedPosition != null && c.AppliedPosition.Contains(search)));
        }

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (jobPositionId.HasValue)
        {
            query = query.Where(c => c.JobPositionId == jobPositionId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(c => c.ApplicationDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
