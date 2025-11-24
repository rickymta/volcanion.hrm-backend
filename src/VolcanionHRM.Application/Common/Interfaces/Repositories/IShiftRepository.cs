using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IShiftRepository : IRepository<Shift>
{
    Task<Shift?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<Shift>> GetActiveShiftsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Shift>> GetByTypeAsync(ShiftType type, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
}
