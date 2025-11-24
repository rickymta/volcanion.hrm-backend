using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FullName,
    string Role
) : IRequest<Result<RegisterResponse>>;

public record RegisterResponse(
    Guid UserId,
    string Email,
    string FullName,
    string Role
);
