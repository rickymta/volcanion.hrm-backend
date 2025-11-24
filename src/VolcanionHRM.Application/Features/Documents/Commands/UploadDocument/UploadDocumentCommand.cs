using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Documents.Commands.UploadDocument;

public record UploadDocumentCommand(
    Guid EmployeeId,
    DocumentType Type,
    string Title,
    string FilePath,
    string FileName,
    long FileSize,
    string? Description,
    DateTime? ExpiryDate,
    Guid UploadedBy
) : IRequest<Result<DocumentResponse>>;

public record DocumentResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    string Type,
    string Title,
    string FilePath,
    string FileName,
    long FileSize,
    DateTime? ExpiryDate,
    bool IsVerified,
    Guid? VerifiedBy,
    DateTime? VerifiedAt
);
