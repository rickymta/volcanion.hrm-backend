using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IPayrollComponentRepository : IRepository<PayrollComponent>
{
    Task<PayrollComponent?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<PayrollComponent>> GetActiveComponentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<PayrollComponent>> GetByTypeAsync(ComponentType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<PayrollComponent>> GetTaxableComponentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<PayrollComponent>> GetStatutoryComponentsAsync(CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
}
