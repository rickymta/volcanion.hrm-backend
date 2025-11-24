using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Documents.Commands.UploadDocument;

namespace VolcanionHRM.Application.Features.Documents.Queries.GetEmployeeDocuments;

public record GetEmployeeDocumentsQuery(Guid EmployeeId) : IRequest<Result<List<DocumentResponse>>>;
