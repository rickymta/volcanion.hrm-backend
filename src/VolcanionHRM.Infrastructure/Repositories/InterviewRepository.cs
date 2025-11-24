using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class InterviewRepository : Repository<Interview>, IInterviewRepository
{
    public InterviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Interview?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(i => i.Candidate)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Interview>> GetByCandidateIdAsync(Guid candidateId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(i => i.CandidateId == candidateId)
            .OrderBy(i => i.ScheduledDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Interview>> GetByInterviewerAsync(Guid interviewerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(i => i.Candidate)
            .Where(i => i.InterviewerIds.Contains(interviewerId))
            .OrderBy(i => i.ScheduledDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Interview>> GetScheduledInterviewsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(i => i.Candidate)
            .Where(i => i.ScheduledDate >= fromDate && i.ScheduledDate <= toDate)
            .OrderBy(i => i.ScheduledDate)
            .ThenBy(i => i.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Interview>> GetByStatusAsync(InterviewStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(i => i.Candidate)
            .Where(i => i.Status == status)
            .OrderBy(i => i.ScheduledDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Interview>> GetUpcomingInterviewsAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(i => i.Candidate)
            .Where(i => i.ScheduledDate >= date && i.Status == InterviewStatus.Scheduled)
            .OrderBy(i => i.ScheduledDate)
            .ThenBy(i => i.StartTime)
            .ToListAsync(cancellationToken);
    }
}
