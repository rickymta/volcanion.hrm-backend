using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Documents.Commands.UploadDocument;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Result<DocumentResponse>>
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UploadDocumentCommandHandler(
        IDocumentRepository documentRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _documentRepository = documentRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DocumentResponse>> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<DocumentResponse>.Failure("Employee not found");
        }

        var document = new Document(
            request.EmployeeId,
            request.Type,
            request.Title,
            request.FilePath,
            request.FileName,
            request.FileSize,
            request.UploadedBy
        );

        await _documentRepository.AddAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new DocumentResponse(
            document.Id,
            document.EmployeeId,
            employee.User.FullName,
            document.Type.ToString(),
            document.Title,
            document.FilePath,
            document.FileName,
            document.FileSize,
            document.ExpiryDate,
            document.IsVerified,
            document.VerifiedBy,
            document.VerifiedAt
        );

        return Result<DocumentResponse>.Success(response);
    }
}
