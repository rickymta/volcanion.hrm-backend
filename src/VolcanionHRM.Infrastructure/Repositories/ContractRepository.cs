using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class ContractRepository : Repository<Contract>, IContractRepository
{
    public ContractRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Employee)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Contract?> GetByContractNumberAsync(string contractNumber, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Employee)
            .FirstOrDefaultAsync(c => c.ContractNumber == contractNumber, cancellationToken);
    }

    public async Task<IEnumerable<Contract>> GetActiveContractsByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(c => c.EmployeeId == employeeId && c.Status == ContractStatus.Active)
            .OrderByDescending(c => c.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Contract>> GetExpiringContractsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Employee)
            .Where(c => c.EndDate.HasValue && 
                       c.EndDate.Value >= fromDate && 
                       c.EndDate.Value <= toDate &&
                       c.Status == ContractStatus.Active)
            .OrderBy(c => c.EndDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Contract>> GetContractsByTypeAsync(ContractType type, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Employee)
            .Where(c => c.Type == type)
            .OrderByDescending(c => c.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ContractNumberExistsAsync(string contractNumber, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(c => c.ContractNumber == contractNumber, cancellationToken);
    }
}
