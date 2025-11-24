using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface ICandidateRepository : IRepository<Candidate>
{
    Task<Candidate?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Candidate>> GetByStatusAsync(CandidateStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Candidate>> GetByRecruiterAsync(Guid recruiterId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Candidate>> GetByJobPositionAsync(Guid jobPositionId, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Candidate> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int pageSize, 
        string? search = null,
        CandidateStatus? status = null,
        Guid? jobPositionId = null,
        CancellationToken cancellationToken = default);
}
