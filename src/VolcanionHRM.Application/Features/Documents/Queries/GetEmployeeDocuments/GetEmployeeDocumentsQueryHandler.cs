using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Documents.Commands.UploadDocument;

namespace VolcanionHRM.Application.Features.Documents.Queries.GetEmployeeDocuments;

public class GetEmployeeDocumentsQueryHandler : IRequestHandler<GetEmployeeDocumentsQuery, Result<List<DocumentResponse>>>
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeDocumentsQueryHandler(
        IDocumentRepository documentRepository,
        IEmployeeRepository employeeRepository)
    {
        _documentRepository = documentRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result<List<DocumentResponse>>> Handle(GetEmployeeDocumentsQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<DocumentResponse>>.Failure("Employee not found");
        }

        var documents = await _documentRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);

        var response = documents.Select(d => new DocumentResponse(
            d.Id,
            d.EmployeeId,
            d.Employee.User.FullName,
            d.Type.ToString(),
            d.Title,
            d.FilePath,
            d.FileName,
            d.FileSize,
            d.ExpiryDate,
            d.IsVerified,
            d.VerifiedBy,
            d.VerifiedAt
        )).ToList();

        return Result<List<DocumentResponse>>.Success(response);
    }
}
