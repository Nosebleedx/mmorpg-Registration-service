using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MmorpgAuth.Data;
using MmorpgAuthBackend.Models;
using MmorpgAuthBackend.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public interface IAuthService
{
    Task<User> GetUserByNameAsync(string userName);
    Task<string> RegisterAsync(RegisterRequest request);
    Task<(string accessToken, string refreshToken)> LoginAsync(LoginRequest request);
    Task<(string accessToken, string refreshToken)> RefreshAsync(RefreshRequest request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly UsersDataService _usersService;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<string> _passwordHasher = new();

    public AuthService(AppDbContext db, IConfiguration config, UsersDataService usersDataService)
    {
        _usersService = usersDataService;
        _db = db;
        _config = config;
    }

    public async Task<User> GetUserByNameAsync(string username)
    {
        var result = await _usersService.GetUserByUsernameAsync(username);
        return result;
    }

    /// <summary>
    /// Регистрирует нового пользователя.
    /// </summary>
    /// <param name="request">Данные для регистрации.</param>
    /// <returns>Сообщение об успешной регистрации.</returns>
    /// <exception cref="Exception">Если имя пользователя или email уже заняты.</exception>
    public async Task<string> RegisterAsync(RegisterRequest request)
    {
        var userByName = await _usersService.GetUserByUsernameAsync(request.Username);
        if (userByName != null)
            throw new Exception("Имя пользователя уже занято");

        var hash = _passwordHasher.HashPassword(request.Username, request.Password);

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = hash,
            RefreshToken = Guid.NewGuid().ToString(),
            RefreshTokenExpiry = DateTime.UtcNow.AddDays(7)
        };

        await _usersService.AddUserAsync(user);

        return "Регистрация успешна";
    }

    /// <summary>
    /// Авторизует пользователя и выдаёт access и refresh токены.
    /// </summary>
    /// <param name="request">Данные для входа.</param>
    /// <returns>Кортеж с access token и refresh token.</returns>
    /// <exception cref="Exception">Если пользователь не найден или неверный пароль.</exception>
    public async Task<(string accessToken, string refreshToken)> LoginAsync(LoginRequest request)
    {
        var user = await _usersService.GetUserByUsernameAsync(request.Username);
        if (user == null)
            throw new Exception("Пользователь не найден");

        var result = _passwordHasher.VerifyHashedPassword(request.Username, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new Exception("Неверный пароль");

        var accessToken = GenerateJwtToken(user);
        var refreshToken = Guid.NewGuid().ToString();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _usersService.UpdateUserAsync(user);

        return (accessToken, refreshToken);
    }

    /// <summary>
    /// Обновляет access token с использованием refresh token.
    /// </summary>
    /// <param name="request">Данные для обновления токена (refresh token).</param>
    /// <returns>Новый кортеж с access token и refresh token.</returns>
    /// <exception cref="Exception">Если refresh token недействителен или просрочен.</exception>
    public async Task<(string accessToken, string refreshToken)> RefreshAsync(RefreshRequest request)
    {
        var user = await _usersService.GetUserByRefreshTokenAsync(request.RefreshToken);
        if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new Exception("Refresh токен недействителен");

        var accessToken = GenerateJwtToken(user);
        var newRefreshToken = Guid.NewGuid().ToString();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _usersService.UpdateUserAsync(user);

        return (accessToken, newRefreshToken);
    }

    /// <summary>
    /// Генерирует JWT access token для пользователя.
    /// </summary>
    /// <param name="user">Пользователь, для которого генерируется токен.</param>
    /// <returns>JWT в виде строки.</returns>
    private string GenerateJwtToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim("userId", user.Id.ToString())
        };

        var keyBytes = Convert.FromBase64String(_config["Jwt:Key"]);
        var key = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
