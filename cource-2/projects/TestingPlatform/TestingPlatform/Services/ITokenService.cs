using practice.Responses.Auth;

namespace practice.Services;

public interface ITokenService
{
    string CreateAccessToken(AuthResponse authResponse);

    string CreateRefreshToken();
}

