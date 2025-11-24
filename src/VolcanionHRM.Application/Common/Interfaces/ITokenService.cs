using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Common.Interfaces;

/// <summary>
/// JWT token service interface
/// </summary>
public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(Guid userId, string ipAddress);
    Task<bool> ValidateRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
}
