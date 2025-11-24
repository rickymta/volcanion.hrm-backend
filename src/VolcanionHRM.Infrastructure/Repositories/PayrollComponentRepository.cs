using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class PayrollComponentRepository : Repository<PayrollComponent>, IPayrollComponentRepository
{
    public PayrollComponentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PayrollComponent?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);
    }

    public async Task<IEnumerable<PayrollComponent>> GetActiveComponentsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayrollComponent>> GetByTypeAsync(ComponentType type, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Type == type && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayrollComponent>> GetTaxableComponentsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.IsTaxable && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PayrollComponent>> GetStatutoryComponentsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.IsStatutory && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(p => p.Code == code, cancellationToken);
    }
}
