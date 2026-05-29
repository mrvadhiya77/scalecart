using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.DTOs.Currencies;

namespace ScaleCart.Web.Services;

public class CurrencyContext : ICurrencyContext
{
    public const string CookieName = "scalecart.currency";

    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _accessor;

    private bool _loaded;
    private CurrencyDto _current = new()
    {
        Code = "INR",
        Symbol = "\u20B9",
        ExchangeRateToBase = 1m,
        IsBase = true,
        IsActive = true
    };
    private IReadOnlyList<CurrencyDto> _all = [];

    public CurrencyContext(ApplicationDbContext context, IHttpContextAccessor accessor)
    {
        _context = context;
        _accessor = accessor;
    }

    public string CurrentCode => _current.Code;
    public string CurrentSymbol => _current.Symbol;
    public decimal CurrentRate => _current.ExchangeRateToBase;

    public async Task EnsureLoadedAsync(CancellationToken cancellationToken = default)
    {
        if (_loaded) return;

        _all = await _context.Currencies
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.IsBase)
            .ThenBy(c => c.Code)
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Symbol = c.Symbol,
                ExchangeRateToBase = c.ExchangeRateToBase,
                IsBase = c.IsBase,
                IsActive = c.IsActive
            })
            .ToListAsync(cancellationToken);

        var preferredCode = _accessor.HttpContext?.Request.Cookies[CookieName];
        var match = (!string.IsNullOrWhiteSpace(preferredCode)
                ? _all.FirstOrDefault(c => string.Equals(c.Code, preferredCode, StringComparison.OrdinalIgnoreCase))
                : null)
            ?? _all.FirstOrDefault(c => c.IsBase)
            ?? _all.FirstOrDefault();

        if (match is not null)
            _current = match;

        _loaded = true;
    }

    public async Task<IReadOnlyList<CurrencyDto>> GetActiveCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        await EnsureLoadedAsync(cancellationToken);
        return _all;
    }

    public decimal ConvertFromBase(decimal baseAmount) =>
        Math.Round(baseAmount * (CurrentRate <= 0 ? 1m : CurrentRate), 2, MidpointRounding.AwayFromZero);

    public string FormatFromBase(decimal baseAmount) => Format(ConvertFromBase(baseAmount));

    public string Format(decimal amount)
    {
        var symbol = string.IsNullOrEmpty(CurrentSymbol) ? CurrentCode : CurrentSymbol;
        return $"{symbol}{amount.ToString("N2", CultureInfo.InvariantCulture)}";
    }

    public void SetCurrent(string code)
    {
        var ctx = _accessor.HttpContext;
        if (ctx is null) return;

        ctx.Response.Cookies.Append(CookieName, code.ToUpperInvariant(), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        if (_loaded)
        {
            var match = _all.FirstOrDefault(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                _current = match;
        }
    }
}
