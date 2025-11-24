using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Documents.Commands.VerifyDocument;

public record VerifyDocumentCommand(
    Guid Id,
    Guid VerifiedBy
) : IRequest<Result<bool>>;
