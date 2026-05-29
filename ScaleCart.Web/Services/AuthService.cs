using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Auth;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;
using ScaleCart.Utilities.Services;
using ScaleCart.Utilities.Settings;

namespace ScaleCart.Web.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IJwtTokenService jwtTokenService,
        Microsoft.Extensions.Options.IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _context = context;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        if (request.Role == UserRole.Vendor)
        {
            _context.Vendors.Add(new Vendor
            {
                UserId = user.Id,
                StoreName = request.StoreName ?? $"{request.FirstName}'s Store",
                Status = VendorStatus.Pending
            });
            await _context.SaveChangesAsync(cancellationToken);
        }

        return await BuildAuthResponseAsync(user, request.Role);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive)
            return null;

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        return await BuildAuthResponseAsync(user, roles.FirstOrDefault() ?? UserRole.Customer);
    }

    public async Task<AuthResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        var stored = await _context.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken);

        if (stored is null || !stored.IsActive)
            return null;

        stored.IsRevoked = true;
        stored.RevokedAt = DateTime.UtcNow;

        var roles = await _userManager.GetRolesAsync(stored.User);
        var response = await BuildAuthResponseAsync(stored.User, roles.FirstOrDefault() ?? UserRole.Customer);
        await _context.SaveChangesAsync(cancellationToken);
        return response;
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(ApplicationUser user, string role)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, expiresAt) = _jwtTokenService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays)
        });
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            Email = user.Email ?? string.Empty,
            Role = role
        };
    }
}
