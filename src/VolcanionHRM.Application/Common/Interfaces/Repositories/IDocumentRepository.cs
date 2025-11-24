using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IDocumentRepository : IRepository<Document>
{
    Task<IEnumerable<Document>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetByTypeAsync(Guid employeeId, DocumentType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetExpiringDocumentsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetExpiredDocumentsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Document>> GetUnverifiedDocumentsAsync(CancellationToken cancellationToken = default);
}
