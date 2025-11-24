using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class PerformanceReviewRepository : Repository<PerformanceReview>, IPerformanceReviewRepository
{
    public PerformanceReviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<PerformanceReview?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.Employee)
            .Include(pr => pr.KPIs)
            .FirstOrDefaultAsync(pr => pr.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<PerformanceReview>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.KPIs)
            .Where(pr => pr.EmployeeId == employeeId)
            .OrderByDescending(pr => pr.Year)
            .ThenByDescending(pr => pr.Period)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PerformanceReview>> GetByReviewerIdAsync(Guid reviewerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.Employee)
            .Where(pr => pr.ReviewerId == reviewerId)
            .OrderByDescending(pr => pr.Year)
            .ThenByDescending(pr => pr.Period)
            .ToListAsync(cancellationToken);
    }

    public async Task<PerformanceReview?> GetByEmployeeAndPeriodAsync(Guid employeeId, int year, ReviewPeriod period, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.KPIs)
            .FirstOrDefaultAsync(pr => pr.EmployeeId == employeeId && 
                                      pr.Year == year && 
                                      pr.Period == period, 
                                cancellationToken);
    }

    public async Task<IEnumerable<PerformanceReview>> GetByStatusAsync(ReviewStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.Employee)
            .Where(pr => pr.Status == status)
            .OrderByDescending(pr => pr.Year)
            .ThenByDescending(pr => pr.Period)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PerformanceReview>> GetPendingReviewsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(pr => pr.Employee)
            .Where(pr => pr.Status == ReviewStatus.Draft || 
                        pr.Status == ReviewStatus.Submitted)
            .OrderBy(pr => pr.ReviewDate)
            .ToListAsync(cancellationToken);
    }
}
