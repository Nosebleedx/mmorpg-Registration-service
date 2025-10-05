namespace MmorpgAuthBackend.Models
{
    public record RegisterRequest(
        string Username,
        string Email,
        string Password
    );

    public record LoginRequest(
        string Username,
        string Password
    );

    public record RefreshRequest(
        string RefreshToken
    );
}
